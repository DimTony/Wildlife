using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Enums;
public enum EmailOutboxStatus
{
    Pending = 0,
    Processing = 1,
    Sent = 2,
    Failed = 3
}
