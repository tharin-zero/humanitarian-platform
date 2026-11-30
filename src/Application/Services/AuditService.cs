using Application.DTOs;
using Application.Interfaces;

namespace Application.Services;

public class AuditService
{
    private readonly IAuditRepository _audit;

    public AuditService(IAuditRepository audit)
    {
        _audit = audit;
    }

    public async Task<AuditPageDto> GetPageAsync(
        int page,
        int pageSize,
        string? action,
        string? entityType,
        Guid? performedByUserId,
        DateTime? fromUtc = null,
        DateTime? toUtc = null)
    {
        if (page < 1)
            throw new ArgumentException("Page must be at least 1.");

        if (pageSize < 1 || pageSize > 100)
            throw new ArgumentException("Page size must be between 1 and 100.");

        var (items, totalCount) = await _audit.GetPageAsync(
            page, pageSize, action?.Trim(), entityType?.Trim(), performedByUserId,
            fromUtc, toUtc);

        var labels = await _audit.GetActorLabelsAsync(
            items.Where(x => x.PerformedByUserId.HasValue)
                .Select(x => x.PerformedByUserId!.Value));

        return new AuditPageDto(
            page,
            pageSize,
            totalCount,
            (int)Math.Ceiling(totalCount / (double)pageSize),
            items.Select(item =>
            {
                var label = item.PerformedByUserId.HasValue &&
                            labels.TryGetValue(item.PerformedByUserId.Value, out var value)
                    ? value
                    : ((string?)null, (string?)null);
                return AuditEventDto.From(item, label.Item1, label.Item2);
            }).ToList());
    }
}
