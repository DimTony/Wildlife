using Domain.Entities;

namespace Application.Interfaces;

public interface IAuditLogRepository
{
    void Add(AuditLog auditLog);
}
