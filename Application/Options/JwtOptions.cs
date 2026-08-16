using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Options;

public sealed class JwtOptions
{
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public string SigningKey { get; set; } = string.Empty;

    public int AccessTokenMinutes { get; set; } = 15;
    public int OnboardingTokenMinutes { get; set; } = 10;
    public int MfaTokenMinutes { get; set; } = 5;
}
