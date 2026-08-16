using Application.Attributes;
using Application.Features.Auth.DTOs;
using Application.Features.Onboarding.DTOs;
using Application.Interfaces;
using Domain.Common;
using Domain.Entities;
using Domain.Events;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Onboarding.Commands;

public record AcceptInvitationCommand(
    [property: AuditRedact]
    string Token,

    [property: AuditRedact]
    string Password,

    string FirstName,
    string LastName)
    : ICommand<Result<OnboardingTokenResponse>>, IAuditableCommand
{
    public string? EntityName => nameof(User);
    public string? EntityId => null;
}

public class AcceptInvitationCommandValidator
    : AbstractValidator<AcceptInvitationCommand>
{
    public AcceptInvitationCommandValidator()
    {
        RuleFor(x => x.Token)
            .NotEmpty();

        RuleFor(x => x.Password)
            .NotEmpty()
            .MinimumLength(8)
            .MaximumLength(100);

        RuleFor(x => x.FirstName)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.LastName)
            .NotEmpty()
            .MaximumLength(100);
    }
}

public sealed class AcceptInvitationHandler(
    UserManager<User> userManager,
    IInvitationRepository invitations,
    IJwtService jwt,
    IInvitationTokenService tokenService)
    : IRequestHandler<
        AcceptInvitationCommand,
        Result<OnboardingTokenResponse>>
{
    public async Task<Result<OnboardingTokenResponse>> Handle(
        AcceptInvitationCommand request,
        CancellationToken cancellationToken)
    {
        var tokenHash = tokenService.Hash(request.Token);

        var invitation = await invitations.GetByTokenHash(
            tokenHash,
            cancellationToken);

        if (invitation is null)
        {
            return Result<OnboardingTokenResponse>.Failure(
                Error.NotFound("Invitation not found."));
        }

        if (invitation.IsRevoked)
        {
            return Result<OnboardingTokenResponse>.Failure(
                Error.Validation("Invitation has been revoked."));
        }

        if (invitation.AcceptedAt is not null)
        {
            return Result<OnboardingTokenResponse>.Failure(
                Error.Conflict("Invitation has already been accepted."));
        }

        if (invitation.ExpiresAt <= DateTime.UtcNow)
        {
            return Result<OnboardingTokenResponse>.Failure(
                Error.Validation("Invitation has expired."));
        }

        if (await userManager.FindByEmailAsync(invitation.Email) is not null)
        {
            return Result<OnboardingTokenResponse>.Failure(
                Error.Conflict(
                    "An account already exists for this invitation."));
        }

        var user = User.Create(
            invitation.Email,
            request.FirstName,
            request.LastName,
            true);

        user.RaiseDomainEvent(new UserCreatedEvent(user.Id, user.Email!, user.FirstName));

        var createResult = await userManager.CreateAsync(
            user,
            request.Password);

        if (!createResult.Succeeded)
        {
            return Result<OnboardingTokenResponse>.Failure(
                Error.Validation(
                    string.Join(
                        " ",
                        createResult.Errors.Select(x => x.Description))));
        }

        user.SetMfaSetupRequired();

        var updateResult = await userManager.UpdateAsync(user);

        if (!updateResult.Succeeded)
        {

            return Result<OnboardingTokenResponse>.Failure(
                Error.Internal("Unable to accept invitation."));
        }

        foreach (var invitationRole in invitation.Roles)
        {
            var roleResult = await userManager.AddToRoleAsync(
                user,
                invitationRole.Role);

            if (!roleResult.Succeeded)
            {
                // Handle transaction/rollback here.
            }
        }

        invitation.Accept();

        var token = jwt.CreateOnboardingToken(
                       user,
                       user.Status);

        return Result<OnboardingTokenResponse>.Success(
            new OnboardingTokenResponse
            {
                Message = "Invitation accepted successfully. Please complete MFA setup.",
                Token = token
            });
    }
}