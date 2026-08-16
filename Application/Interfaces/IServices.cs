using Domain.Entities;
using Domain.Enums;
using Application.Features.Auth.DTOs;

namespace Application.Interfaces;
public interface IEmailService
{
    Task SendEmail(
        string to,
        string subject,
        string htmlBody,
        CancellationToken cancellationToken = default);
}

public interface IInvitationTokenService
{
    (string RawToken, string Hash) Create();
    string Hash(string token);
}

public interface IJwtService
{
    string CreateAccessToken(User user, IEnumerable<string> roles);

    (string RawToken, string Hash) CreateRefreshToken();

    string CreateOnboardingToken(
        User user,
        AccountStatus onboardingStep);

    string CreateMfaChallengeToken(
        User user);

    MfaChallenge? ValidateMfaChallengeToken(
        string token);

}

public interface IPermissionService
{
    Task<bool> HasPermission(string permission,
        CancellationToken cancellationToken = default);
}