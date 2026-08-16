using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Onboarding.DTOs;

public record AcceptInvitationRequest(
    string Token,
    string Password,
    string FirstName,
    string LastName);