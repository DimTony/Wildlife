using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Auth.DTOs;
public sealed record AuthResponse
{
    public string TokenType { get; init; } = string.Empty;

    public string? AccessToken { get; init; }

    public string? RefreshToken { get; init; }

    public string? OnboardingToken { get; init; }
    public string? MfaToken { get; init; }

    public int ExpiresIn { get; init; }
}