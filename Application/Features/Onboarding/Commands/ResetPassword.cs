using Application.Attributes;
using Application.Features.Auth.DTOs;
using Application.Features.Onboarding.DTOs;
using Application.Interfaces;
using Domain.Common;
using Domain.Constants;
using Domain.Entities;
using Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using System.Security.Cryptography;
using System.Text;

namespace Application.Features.Onboarding.Commands;

public record ResetPasswordCommand(
    Guid UserId,

    [property: AuditRedact]
    string Token,

    [property: AuditRedact]
    string NewPassword)
    : ICommand<Result<OnboardingTokenResponse>>, IAuditableCommand
{
    public string? EntityName => nameof(User);
    public string? EntityId => null;
}

public class ResetPasswordCommandValidator
    : AbstractValidator<ResetPasswordCommand>
{
    public ResetPasswordCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty()
            .WithMessage("User ID is required.");

        RuleFor(x => x.Token)
            .NotEmpty()
            .WithMessage("Token is required.");

        RuleFor(x => x.NewPassword)
            .NotEmpty()
            .WithMessage("New password is required.");
    }
}

public sealed class ResetPasswordHandler(
    UserManager<User> userManager,
    IJwtService jwt,
    ILogger<ResetPasswordHandler> logger)
    : IRequestHandler<ResetPasswordCommand, Result<OnboardingTokenResponse>>
{
    public async Task<Result<OnboardingTokenResponse>> Handle(
        ResetPasswordCommand request,
        CancellationToken cancellationToken)
    {
        var user = await userManager.FindByIdAsync(
            request.UserId.ToString());

        if (user is null)
        {
            logger.LogWarning(
                "Password reset attempted for unknown user {UserId}",
                request.UserId);

            return Result<OnboardingTokenResponse>.Failure(
                Error.Validation("Invalid password reset request."));
        }

        var isSuperAdmin = await userManager.IsInRoleAsync(
            user,
            Roles.SuperAdmin);

        //var isManager = await userManager.IsInRoleAsync(
        //    user,
        //    Roles.Manager);

        //if (!isSuperAdmin && !isManager)
        if (!isSuperAdmin)
            {
            logger.LogWarning(
                "Password reset attempted for unauthorized user {UserId}",
                user.Id);

            return Result<OnboardingTokenResponse>.Failure(
                Error.Validation("Password reset is not available for this account."));
        }

        if (user.Status != AccountStatus.PendingPasswordChange)
        {
            logger.LogWarning(
                "Password reset attempted for user {UserId} with status {Status}",
                user.Id,
                user.Status);

            return Result<OnboardingTokenResponse>.Failure(
                Error.Validation("Password reset is not available for this account."));
        }

        var decodedResetToken = Uri.UnescapeDataString(request.Token);

        //logger.LogInformation(
        //    "Received reset token for {UserId}. Length={Length}, Hash={Hash}",
        //    user.Id,
        //    decodedResetToken.Length,
        //    Convert.ToHexString(
        //        SHA256.HashData(
        //            Encoding.UTF8.GetBytes(decodedResetToken))));


        var result = await userManager.ResetPasswordAsync(
            user,
            decodedResetToken,
            request.NewPassword);

        if (!result.Succeeded)
        {
            logger.LogWarning(
                "Password reset failed for user {UserId}. Errors: {Errors}",
                user.Id,
                string.Join(
                    "; ",
                    result.Errors.Select(e => $"{e.Code}: {e.Description}")));
            //logger.LogWarning(
            //    "Invalid password reset token for user {UserId}",
            //    user.Id);

            return Result<OnboardingTokenResponse>.Failure(
                Error.Validation("Invalid or expired password reset link."));
        }

        user.SetMfaSetupRequired();

        var updateResult = await userManager.UpdateAsync(user);

        if (!updateResult.Succeeded)
        {
            logger.LogError(
                "Failed to update user {UserId} after password reset",
                user.Id);

            return Result<OnboardingTokenResponse>.Failure(
                Error.Internal("Unable to complete password reset."));
        }

        var token = jwt.CreateOnboardingToken(
                        user,
                        user.Status);

        return Result<OnboardingTokenResponse>.Success(
            new OnboardingTokenResponse
            {
                Message = "Password has been set successfully. Please complete MFA setup.",
                Token = token
            });
    }
}