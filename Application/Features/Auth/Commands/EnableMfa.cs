using Application.Attributes;
using Application.Features.Auth.DTOs;
using Application.Features.Onboarding.DTOs;
using Application.Interfaces;
using Domain.Common;
using Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;


namespace Application.Features.Auth.Commands;

public sealed record EnableMfaCommand(
    [property: AuditRedact]
    string Code)
    : ICommand<Result<MfaConfirmationResponse>>, IAuditableCommand
{
    public string? EntityName => nameof(User);
    public string? EntityId => null;
}

public sealed class EnableMfaHandler(
    UserManager<User> userManager,
    ICurrentUser currentUser)
    : IRequestHandler<
        EnableMfaCommand,
        Result<MfaConfirmationResponse>>
{
    public async Task<Result<MfaConfirmationResponse>> Handle(
        EnableMfaCommand request,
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
            return Result<MfaConfirmationResponse>.Failure(
                Error.Validation("Invalid verification code."));
        }

        var enableResult =
            await userManager.SetTwoFactorEnabledAsync(
                user,
                true);

        if (!enableResult.Succeeded)
        {
            return Result<MfaConfirmationResponse>.Failure(
                Error.Unauthorized("Unable to enable MFA."));
        }

        var recoveryCodes =
            await userManager.GenerateNewTwoFactorRecoveryCodesAsync(
                user,
                10);

        if (recoveryCodes is null)
        {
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