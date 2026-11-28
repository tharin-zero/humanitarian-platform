using Domain.Entities;

namespace Application.DTOs;

public record AuditEventDto(
    Guid Id,
    string Action,
    string EntityType,
    Guid EntityId,
    Guid? PerformedByUserId,
    string Details,
    DateTime OccurredAt)
{
    public static AuditEventDto From(AuditEvent item) => new(
        item.Id,
        item.Action,
        item.EntityType,
        item.EntityId,
        item.PerformedByUserId,
        item.Details,
        item.OccurredAt);
}

public record AuditPageDto(
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages,
    IReadOnlyList<AuditEventDto> Items);
