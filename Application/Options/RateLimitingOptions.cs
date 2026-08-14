using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Options;

public sealed class RateLimitOptions
{
    public const string SectionName = "RateLimiting";

    public Dictionary<string, RateLimitPolicyOptions> Policies { get; set; }
        = new();

    public string DefaultPolicy { get; set; } = "Api";
}

public sealed class RateLimitPolicyOptions
{
    public int PermitLimit { get; set; }

    public int WindowSeconds { get; set; }

    public int QueueLimit { get; set; } = 0;
}