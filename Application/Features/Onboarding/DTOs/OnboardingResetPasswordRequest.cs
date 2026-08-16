using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Onboarding.DTOs;

public record OnboardingResetPasswordRequest(string NewPassword)
{
    public static OnboardingResetPasswordRequest Create(string newPassword) => new(newPassword);
}
