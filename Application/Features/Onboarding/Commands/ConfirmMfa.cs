using Application.Attributes;
using Application.Features.Onboarding.DTOs;
using Application.Interfaces;
using Domain.Common;
using Domain.Entities;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Onboarding.Commands;

public record ConfirmMfaCommand(
    [property: AuditRedact]
    string Code)
    : ICommand<Result<MfaConfirmationResponse>>, IAuditableCommand
{
    public string? EntityName => nameof(User);
    public string? EntityId => null;
}

public class ConfirmMfaCommandValidator
    : AbstractValidator<ConfirmMfaCommand>
{
    public ConfirmMfaCommandValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty()
            .Length(6)
            .Matches("^[0-9]+$");
    }
}

public sealed class ConfirmMfaHandler(
    UserManager<User> userManager,
    ICurrentUser currentUser,
    ILogger<ConfirmMfaHandler> logger)
    : IRequestHandler<
        ConfirmMfaCommand,
        Result<MfaConfirmationResponse>>
{
    public async Task<Result<MfaConfirmationResponse>> Handle(
        ConfirmMfaCommand request,
        CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId;

        var user = await userManager.FindByIdAsync(
            userId.ToString()!);

        if (user is null)
        {
            return Result<MfaConfirmationResponse>.Failure(
                Error.Unauthorized("Unable to enable MFA."));
        }

        var code = request.Code
            .Replace(" ", string.Empty)
            .Replace("-", string.Empty);

        if (code.Length != 6 ||
            !code.All(char.IsDigit))
        {
            return Result<MfaConfirmationResponse>.Failure(
                Error.Validation("Invalid verification code."));
        }

        var isValid =
            await userManager.VerifyTwoFactorTokenAsync(
                user,
                TokenOptions.DefaultAuthenticatorProvider,
                code);

        if (!isValid)
        {
            logger.LogWarning(
                "Invalid MFA setup code for user {UserId}",
                user.Id);

            return Result<MfaConfirmationResponse>.Failure(
                Error.Validation("Invalid verification code."));
        }

        var enableResult =
            await userManager.SetTwoFactorEnabledAsync(
                user,
                true);

        if (!enableResult.Succeeded)
        {
            logger.LogError(
                "Failed to enable MFA for user {UserId}. Errors: {Errors}",
                user.Id,
                string.Join(
                    ", ",
                    enableResult.Errors.Select(x => x.Code)));

            return Result<MfaConfirmationResponse>.Failure(
                Error.Unauthorized("Unable to enable MFA."));
        }

        user.SetActive();

        var recoveryCodes =
            await userManager.GenerateNewTwoFactorRecoveryCodesAsync(
                user,
                10);

        if (recoveryCodes is null)
        {
            logger.LogError(
                "MFA enabled but recovery codes could not be generated for user {UserId}",
                user.Id);

            return Result<MfaConfirmationResponse>.Failure(
                Error.Internal("MFA was enabled, but recovery codes could not be generated."));
        }

        return Result<MfaConfirmationResponse>.Success(
            new MfaConfirmationResponse
            {
                Message = "MFA enabled successfully.",
                RecoveryCodes = recoveryCodes.ToList()
            });
    }
}