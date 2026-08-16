using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Auth.DTOs;

public sealed record MfaTokenResponse
{
    public required string Message { get; init; }
    public required string Token { get; init; }
}
