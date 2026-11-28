using Domain.Entities;

namespace Application.Interfaces;

public interface IAuditRepository
{
    Task AddAsync(AuditEvent auditEvent);

    Task<(List<AuditEvent> Items, int TotalCount)> GetPageAsync(
        int page,
        int pageSize,
        string? action,
        string? entityType,
        Guid? performedByUserId);
}
