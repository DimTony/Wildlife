using Domain.Common;

namespace Domain.Entities;
public class AuditLog : EntityBase
{
    public Guid? UserId { get; set; }

    public string Action { get; set; } = null!;

    public string? EntityName { get; set; }

    public string? EntityId { get; set; }

    public string Payload { get; set; } = null!;

    public DateTime OccurredOnUtc { get; set; }

    public string? IpAddress { get; set; }

    public AuditOutcome Outcome { get; set; }

    public string? ErrorMessage { get; set; }
}