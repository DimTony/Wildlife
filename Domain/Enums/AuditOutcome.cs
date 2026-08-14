namespace Domain.Common;

public enum AuditOutcome
{
    Success = 1,
    BusinessFailure = 2,
    TechnicalFailure = 3,
    SecurityBlocked = 4
}