using Application.Features.Auth.DTOs;
using Application.Interfaces;
using Domain.Common;
using Domain.Entities;
using Domain.Events;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace Application.Features.Auth.Commands;
public record RegisterCommand(
    string Email,
    string Password,
    string FirstName,
    string LastName,
    string? IpAddress = null,
    string? UserAgent = null)
    //: IRequest<Result<MessageResponse>>;
    : ICommand<Result<MessageResponse>>, IAuditableCommand
{
    public string? EntityName => nameof(User);
    public string? EntityId => null;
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
    UserManager<User> userManager)
    : IRequestHandler<RegisterCommand, Result<MessageResponse>>
{


    public async Task<Result<MessageResponse>> Handle(
        RegisterCommand request,
        CancellationToken cancellationToken)
    {
        var existingUser =
            await userManager.FindByEmailAsync(request.Email);

        if (existingUser is not null)
        {
            return Result<MessageResponse>.Failure(
                Error.Validation(
                    "Email already exists."));
        }

        var user = User.Create(
            request.Email,
            request.FirstName,
            request.LastName);

        user.RaiseDomainEvent(new UserCreatedEvent(user.Id, DateTime.UtcNow));

        await userManager.CreateAsync(user, request.Password);

        //await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<MessageResponse>.Success(
            new MessageResponse(
                "User registered successfully."));
    }
}