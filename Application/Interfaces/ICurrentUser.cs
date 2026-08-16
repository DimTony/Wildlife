using System.Security.Claims;

namespace Application.Interfaces;

public interface ICurrentUser
{
    ClaimsPrincipal Principal { get; }
    Guid? UserId { get; }

    string? Email { get; }

    bool IsAuthenticated { get; }

    bool IsInRole(string role);

    string? TokenType { get; }

    string? OnboardingStep { get; }
    string IpAddress { get; }
}