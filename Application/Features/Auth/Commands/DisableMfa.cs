using Application.Attributes;
using Application.Features.Auth.DTOs;
using Application.Interfaces;
using Domain.Common;
using Domain.Entities;
using Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Application.Features.Auth.Commands;

public record DisableMfaCommand(
    [property: AuditRedact]
    string Code)
        : ICommand<Result<MessageResponse>>, IAuditableCommand
{
    public string? EntityName => nameof(User);
    public string? EntityId => null;
}

public class DisableMfaHandler(
    UserManager<User> userManager,
    ICurrentUser currentUser)
    : IRequestHandler<DisableMfaCommand, Result<MessageResponse>>
{
    public async Task<Result<MessageResponse>> Handle(
        DisableMfaCommand cmd,
        CancellationToken ct)
    {
        var userId = currentUser.UserId;

        var user = await userManager.FindByIdAsync(
            userId.ToString()!);

        if (user is null)
        {
            return Result<MessageResponse>.Failure(
                Error.Unauthorized("Unable to disable MFA."));
        }

        if (!user.TwoFactorEnabled)
        {
            return Result<MessageResponse>.Failure(
                Error.Conflict("MFA is not enabled."));
        }

        var valid = await userManager.VerifyTwoFactorTokenAsync(
            user,
            TokenOptions.DefaultAuthenticatorProvider,
            cmd.Code);

        if (!valid)
        {
            return Result<MessageResponse>.Failure(
                Error.Unauthorized("Invalid MFA code."));
        }

        await userManager.ResetAuthenticatorKeyAsync(user);

        user.TwoFactorEnabled = false;

        var result = await userManager.UpdateAsync(user);

        if (!result.Succeeded)
        {
            return Result<MessageResponse>.Failure(
                Error.Internal("Unable to disable MFA."));
        }

        return Result<MessageResponse>.Success(
            new MessageResponse("MFA disabled successfully."));
    }
}