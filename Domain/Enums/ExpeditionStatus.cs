using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Enums;

public enum ExpeditionStatus
{
    Draft = 0,
    Published = 1,
    InProgress = 2,
    Cancelled = 3,
    Closed = 4,
    Completed = 5
}