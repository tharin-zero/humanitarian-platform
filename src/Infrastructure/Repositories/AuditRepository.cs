using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class AuditRepository : IAuditRepository
{
    private readonly AppDbContext _context;

    public AuditRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(AuditEvent auditEvent)
    {
        _context.AuditEvents.Add(auditEvent);
        await _context.SaveChangesAsync();
    }

    public Task<(List<AuditEvent> Items, int TotalCount)> GetPageAsync(
        int page,
        int pageSize,
        string? action,
        string? entityType,
        Guid? performedByUserId) =>
        GetPageAsync(page, pageSize, action, entityType, performedByUserId, null, null);

    public async Task<(List<AuditEvent> Items, int TotalCount)> GetPageAsync(
        int page,
        int pageSize,
        string? action,
        string? entityType,
        Guid? performedByUserId,
        DateTime? fromUtc,
        DateTime? toUtc)
    {
        var query = _context.AuditEvents.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(action))
            query = query.Where(e => e.Action == action);

        if (!string.IsNullOrWhiteSpace(entityType))
            query = query.Where(e => e.EntityType == entityType);

        if (performedByUserId.HasValue)
            query = query.Where(e => e.PerformedByUserId == performedByUserId.Value);

        if (fromUtc.HasValue)
            query = query.Where(e => e.OccurredAt >= fromUtc.Value);

        if (toUtc.HasValue)
            query = query.Where(e => e.OccurredAt < toUtc.Value);

        var totalCount = await query.CountAsync();
        var items = await query
            .OrderByDescending(e => e.OccurredAt)
            .ThenByDescending(e => e.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<Dictionary<Guid, (string Name, string? Role)>> GetActorLabelsAsync(
        IEnumerable<Guid> userIds)
    {
        var ids = userIds.Distinct().ToList();
        if (ids.Count == 0) return new();

        return await _context.Users.AsNoTracking()
            .Where(u => ids.Contains(u.Id))
            .ToDictionaryAsync(
                u => u.Id,
                u => (string.IsNullOrWhiteSpace(u.FullName) ? u.Email : u.FullName,
                      (string?)u.Role.ToString()));
    }
}
