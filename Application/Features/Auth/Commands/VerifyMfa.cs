using Application.Attributes;
using Application.Features.Auth.DTOs;
using Application.Interfaces;
using Domain.Common;
using Domain.Entities;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Auth.Commands;

public record VerifyMfaCommand(
    [property: AuditRedact]
    string MfaToken,

    [property: AuditRedact]
    string Code,

    string? IpAddress = null,
    string? UserAgent = null)
        : ICommand<Result<AuthResponse>>, IAuditableCommand
{
    public string? EntityName => nameof(User);
    public string? EntityId => null;
}

public class VerifyMfaCommandValidator : AbstractValidator<VerifyMfaCommand>
{
    public VerifyMfaCommandValidator()
    {
        RuleFor(x => x.MfaToken)
            .NotEmpty().WithMessage("MFA token is required.");

        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("MFA code is required.");
    }
}

public class VerifyMfaHandler(
    UserManager<User> userManager,
    IRefreshTokenRepository refreshTokens,
    IJwtService jwt)
    : IRequestHandler<VerifyMfaCommand, Result<AuthResponse>>
{
    public async Task<Result<AuthResponse>> Handle(
        VerifyMfaCommand cmd,
        CancellationToken ct)
    {
        var challenge = jwt.ValidateMfaChallengeToken(cmd.MfaToken);

        if (challenge is null)
        {
            return Result<AuthResponse>.Failure(
                Error.Unauthorized("Invalid or expired MFA challenge."));
        }

        var user = await userManager.FindByIdAsync(challenge.UserId);

        if (user is null)
        {
            return Result<AuthResponse>.Failure(
                Error.Unauthorized("Invalid MFA challenge."));
        }

        var valid = await userManager.VerifyTwoFactorTokenAsync(
            user,
            TokenOptions.DefaultAuthenticatorProvider,
            cmd.Code);

        if (!valid)
        {
            var recoveryResult =
                await userManager.RedeemTwoFactorRecoveryCodeAsync(
                    user,
                    cmd.Code);

            if (!recoveryResult.Succeeded)
            {
                return Result<AuthResponse>.Failure(
                    Error.Unauthorized("Invalid MFA code."));
            }
        }

        var roles = await userManager.GetRolesAsync(user);

        var accessToken =
            jwt.CreateAccessToken(user, roles);

        var (rawToken, hash) = jwt.CreateRefreshToken();

        var refreshToken = RefreshToken.Create(
            user.Id,
            hash,
            DateTime.UtcNow.AddDays(7),
            cmd.IpAddress,
            null,
            cmd.UserAgent);

        refreshTokens.Add(refreshToken);

        return Result<AuthResponse>.Success(
            new AuthResponse
            {
                AccessToken = accessToken,
                RefreshToken = rawToken,
                ExpiresIn = 900,
                TokenType = "Bearer"
            });
    }
}