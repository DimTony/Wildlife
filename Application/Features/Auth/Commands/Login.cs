using Application.Attributes;
using Application.Features.Auth.DTOs;
using Application.Interfaces;
using Domain.Common;
using Domain.Entities;
using Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Auth.Commands;

public record LoginCommand(
    string Email,

    [property: AuditRedact]
    string Password, 

    string? IpAddress = null,
    string? UserAgent = null)
        : ICommand<Result<AuthResponse>>, IAuditableCommand
{
    public string? EntityName => nameof(User);
    public string? EntityId => null;
}

public class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Email must be a valid email address.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required.");
    }
}

public class LoginHandler(
    UserManager<User> userManager,
    IRefreshTokenRepository refreshTokens,
    IJwtService jwt)
    : IRequestHandler<LoginCommand, Result<AuthResponse>>
{
    public async Task<Result<AuthResponse>> Handle(
        LoginCommand cmd,
        CancellationToken ct)
    {
        var email = cmd.Email.Trim();

        var user = await userManager.FindByEmailAsync(email);

        if (user is null)
        {
            return Result<AuthResponse>.Failure(
                Error.Unauthorized("Invalid email or password."));
        }

        if (!user.EmailConfirmed)
        {
            return Result<AuthResponse>.Failure(
                Error.Forbidden(
                    "Your account has not been verified."));
        }

        var passwordValid =
            await userManager.CheckPasswordAsync(
                user,
                cmd.Password);

        if (!passwordValid)
        {
            return Result<AuthResponse>.Failure(
                Error.Unauthorized(
                    "Invalid email or password."));
        }

        var roles = await userManager.GetRolesAsync(user);

        return user.Status switch
        {
            AccountStatus.PendingPasswordChange =>
                CreatePasswordChangeOnboardingResponse(
                    user),

            AccountStatus.PendingMfaSetup =>
                CreateMfaOnboardingResponse(
                    user),

            AccountStatus.Active =>
                await HandleActiveLogin(user, roles, cmd, ct),

            AccountStatus.Suspended =>
                Result<AuthResponse>.Failure(
                    Error.Forbidden(
                        "Your account has been suspended.")),

            AccountStatus.Locked =>
                Result<AuthResponse>.Failure(
                    Error.Forbidden(
                        "Your account is locked.")),

            _ =>
                Result<AuthResponse>.Failure(
                    Error.Forbidden(
                        "Your account cannot currently sign in."))
        };
    }

    private Result<AuthResponse> CreatePasswordChangeOnboardingResponse(
            User user)
    {
        var token = jwt.CreateOnboardingToken(
                        user,
                        user.Status);


        return Result<AuthResponse>.Success(
            new AuthResponse
            {
                OnboardingToken = token,
                ExpiresIn = 600,
                TokenType = "Onboarding/ResetPassword"
            });
    }

    private Result<AuthResponse> CreateMfaOnboardingResponse(
            User user)
    {
        var token = jwt.CreateOnboardingToken(
                        user,
                        user.Status);

        return Result<AuthResponse>.Success(
            new AuthResponse
            {
                OnboardingToken = token,
                ExpiresIn = 600,
                TokenType = "Onboarding/SetupMfa"
            });
    }

    private async Task<Result<AuthResponse>>
        CreateTokens(
            User user,
            IList<string> roles,
            LoginCommand cmd,
            CancellationToken ct)
    {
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
                TokenType = "Access"
            });
    }

    private Result<AuthResponse> CreateMfaRequiredResponse(User user)
    {
        var token = jwt.CreateMfaChallengeToken(user);

        return Result<AuthResponse>.Success(
            new AuthResponse
            {
                MfaToken = token,
                ExpiresIn = 300,
                TokenType = "Mfa/Verify"
            });
    }

    private async Task<Result<AuthResponse>> HandleActiveLogin(
        User user,
        IList<string> roles,
        LoginCommand cmd,
        CancellationToken ct)
    {
        if (user.TwoFactorEnabled)
        {
            return CreateMfaRequiredResponse(user);
        }

        return await CreateTokens(user, roles, cmd, ct);
    }
}