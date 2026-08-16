using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Onboarding.DTOs;

public record InvitationInfoResponse(
    string Email,
    IReadOnlyCollection<string> Roles,
    DateTime ExpiresAt);
