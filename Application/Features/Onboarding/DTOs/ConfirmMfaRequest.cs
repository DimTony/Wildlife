using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Onboarding.DTOs;

public record ConfirmMfaRequest(string Code)
{
    public static ConfirmMfaRequest Create(string code) => new(code);
}