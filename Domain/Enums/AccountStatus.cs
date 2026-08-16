using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Enums;

public enum AccountStatus
{
    PendingPasswordChange = 1,
    PendingMfaSetup = 2,
    PendingEmailVerification = 3,
    PendingApproval = 4,
    Locked = 5,
    Active = 6,
    Suspended = 7

}