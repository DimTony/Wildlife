using Application.Attributes;
using Application.Features.Auth.DTOs;
using Application.Interfaces;
using Domain.Common;
using Domain.Entities;
using Domain.Events;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace Application.Features.Auth.Commands;
public record RegisterCommand(
    string Email,

    [property: AuditRedact]
    string Password,

    string FirstName,
    string LastName,
    string? IpAddress = null,
    string? UserAgent = null)
    : ICommand<Result<MessageResponse>>, IAuditableCommand
{
    public string? EntityName => nameof(User);
    public string? EntityId => null;
}

public class RegisterCommandValidator
    : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage("Email is required.")
            .EmailAddress()
            .WithMessage("Email must be a valid email address.");

        RuleFor(x => x.Password)
            .NotEmpty()
            .WithMessage("Password is required.");

        RuleFor(x => x.FirstName)
            .NotEmpty()
            .WithMessage("First name is required.");

        RuleFor(x => x.LastName)
            .NotEmpty()
            .WithMessage("Last name is required.");
    }
}

// ============  FOR UPDATES =============
//public record UpdateExpeditionCommand(
//    Guid ExpeditionId,
//    string Name)
//    : ICommand<Result>,
//      IAuditableCommand
//{
//    public string? EntityName => "Expedition";

//    public string? EntityId => ExpeditionId.ToString();
//}

public sealed class RegisterHandler(
    UserManager<User> userManager,
    ILogger<RegisterHandler> logger)
    : IRequestHandler<RegisterCommand, Result<MessageResponse>>
{
    private const string GenericMessage =
        "If registration is available for this email address, your account has been created. Please check your email for next steps.";

    public async Task<Result<MessageResponse>> Handle(
        RegisterCommand request,
        CancellationToken cancellationToken)
    {
        var email = request.Email.Trim();
        var firstName = request.FirstName.Trim();
        var lastName = request.LastName.Trim();
        var password = request.Password.Trim();

        var existingUser =
            await userManager.FindByEmailAsync(email);

        if (existingUser is not null)
        {
            _ = userManager.PasswordHasher.HashPassword(
                existingUser,
                password);

            return Result<MessageResponse>.Success(
                new MessageResponse(GenericMessage));
        }

        var user = User.Create(
            email,
            firstName,
            lastName);

        user.RaiseDomainEvent(new UserCreatedEvent(user.Id, user.Email!, user.FirstName));

        IdentityResult identityResult;

        try
        {
            identityResult =
                await userManager.CreateAsync(
                    user,
                    password);
        }
        catch (Exception ex)
        {
            logger.LogError(
                ex,
                "Unexpected exception while creating user. " +
                "UserId: {UserId}, Email: {Email}",
                user.Id,
                email);

            return Result<MessageResponse>.Success(
                new MessageResponse(GenericMessage));
        }

        if (!identityResult.Succeeded)
        {
            var errors = identityResult.Errors.ToArray();

            logger.LogWarning(
                "Identity user creation failed. UserId: {UserId}, Email: {Email}, Errors: {Errors}",
                user.Id,
                email,
                string.Join(
                    " | ",
                    errors.Select(e => $"{e.Code}: {e.Description}")));

            var duplicateError =
                errors.Any(e =>
                    e.Code is "DuplicateEmail" or "DuplicateUserName");

            if (duplicateError)
            {
                return Result<MessageResponse>.Success(
                    new MessageResponse(GenericMessage));
            }

            // Non-enumeration-sensitive validation failure.
            var validationErrors = errors
                .Select(e => e.Description)
                .ToArray();

            return Result<MessageResponse>.Failure(
                Error.Validation(
                    string.Join(" ", validationErrors)));
        }


        return Result<MessageResponse>.Success(
                new MessageResponse(GenericMessage));
    }
}