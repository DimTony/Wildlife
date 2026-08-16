using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Onboarding.DTOs;

public record ChangeInitialPasswordRequest(string CurrentPassword, string NewPassword)
{
    public static ChangeInitialPasswordRequest Create(string currentPassword, string newPassword) => new(currentPassword, newPassword);
}
