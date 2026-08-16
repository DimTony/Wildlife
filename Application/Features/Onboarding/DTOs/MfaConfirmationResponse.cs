using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Onboarding.DTOs;

public sealed record MfaConfirmationResponse
{
    public required string Message { get; init; }
    public required IReadOnlyList<string> RecoveryCodes { get; init; }

}