using Domain.Entities;

namespace Application.Interfaces;

public interface IAuditRepository
{
    Task AddAsync(AuditEvent auditEvent);
}
