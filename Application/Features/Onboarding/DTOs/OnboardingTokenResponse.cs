using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Onboarding.DTOs;

public sealed record OnboardingTokenResponse
{
    public required string Message { get; init; } 

    public required string Token { get; init; }
}