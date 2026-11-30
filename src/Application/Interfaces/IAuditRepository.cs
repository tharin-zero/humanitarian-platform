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

    Task<(List<AuditEvent> Items, int TotalCount)> GetPageAsync(
        int page,
        int pageSize,
        string? action,
        string? entityType,
        Guid? performedByUserId,
        DateTime? fromUtc,
        DateTime? toUtc) =>
        GetPageAsync(page, pageSize, action, entityType, performedByUserId);

    Task<Dictionary<Guid, (string Name, string? Role)>> GetActorLabelsAsync(
        IEnumerable<Guid> userIds) =>
        Task.FromResult(new Dictionary<Guid, (string Name, string? Role)>());
}
