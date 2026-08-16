using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Auth.DTOs;
public record VerifyMfaRequest(string MfaToken, string Code)
{
    public static VerifyMfaRequest Create(string mfaToken, string code) => new(mfaToken, code);
}