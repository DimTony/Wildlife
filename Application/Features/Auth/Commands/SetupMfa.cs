using Application.Features.Onboarding.DTOs;
using Application.Interfaces;
using Domain.Common;
using Domain.Entities;
using Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Auth.Commands;
public sealed record SetupMfaCommand()
    : ICommand<Result<MfaSetupResponse>>, IAuditableCommand
{
    public string? EntityName => nameof(User);
    public string? EntityId => null;
}

public sealed class SetupMfaHandler(
    UserManager<User> userManager,
    ICurrentUser currentUser,
    IConfiguration configuration)
    : IRequestHandler<
        SetupMfaCommand,
        Result<MfaSetupResponse>>
{
    public async Task<Result<MfaSetupResponse>> Handle(
        SetupMfaCommand request,
        CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId;

        var user = await userManager.FindByIdAsync(
            userId.ToString()!);

        if (user is null)
        {
            return Result<MfaSetupResponse>.Failure(
                Error.Unauthorized("Unable to configure MFA."));
        }

        if (user.Status != AccountStatus.Active)
        {
            return Result<MfaSetupResponse>.Failure(
                Error.Forbidden(
                    "MFA setup is not available for this account."));
        }

        var key = await userManager.GetAuthenticatorKeyAsync(user);

        if (string.IsNullOrWhiteSpace(key))
        {
            var resetResult =
                await userManager.ResetAuthenticatorKeyAsync(user);

            if (!resetResult.Succeeded)
            {
                return Result<MfaSetupResponse>.Failure(
                    Error.Internal("Unable to configure MFA."));
            }

            key = await userManager.GetAuthenticatorKeyAsync(user);
        }

        if (string.IsNullOrWhiteSpace(key))
        {
            return Result<MfaSetupResponse>.Failure(
                Error.Internal("Unable to configure MFA."));
        }

        var email = await userManager.GetEmailAsync(user);

        if (string.IsNullOrWhiteSpace(email))
        {
            return Result<MfaSetupResponse>.Failure(
                Error.Internal("Unable to configure MFA."));
        }

        var appName = configuration["Application:Name"];

        if (string.IsNullOrWhiteSpace(appName))
        {
            throw new InvalidOperationException(
                "Application:Name is not configured.");
        }

        var authenticatorUri = GenerateAuthenticatorUri(
            appName,
            email,
            key);

        return Result<MfaSetupResponse>.Success(
            new MfaSetupResponse
            {
                Message = "Generate MFA QR Code using URI and scan on authenticator app",
                Key = key,
                AuthenticatorUri = authenticatorUri
            });
    }

    private static string GenerateAuthenticatorUri(
        string appName,
        string email,
        string key)
    {
        var encodedAppName = Uri.EscapeDataString(appName);
        var encodedEmail = Uri.EscapeDataString(email);

        return
            $"otpauth://totp/" +
            $"{encodedAppName}:{encodedEmail}" +
            $"?secret={key}" +
            $"&issuer={encodedAppName}" +
            $"&digits=6" +
            $"&period=30";
    }

}