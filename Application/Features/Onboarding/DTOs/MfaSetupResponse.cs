using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Onboarding.DTOs;

public sealed record MfaSetupResponse
{
    public required string Message { get; init; }
    public required string Key { get; init; }
    public required string AuthenticatorUri { get; init; }

}