using Domain.Entities;
using Domain.Enums;

namespace Application.DTOs;

// What the API returns for a request. Hides internal fields such as RequestedByUserId.
public record AssistanceRequestResponseDto(
    Guid Id,
    string Title,
    string Description,
    ResourceCategory AidNeeded,
    int PeopleAffected,
    UrgencyLevel Urgency,
    RequestStatus Status,
    double Latitude,
    double Longitude,
    Guid CrisisEventId,
    DateTime CreatedAt,
    string? RequestedByName = null)
{
    public static AssistanceRequestResponseDto From(
        AssistanceRequest r,
        string? requestedByName = null) => new(
        r.Id, r.Title, r.Description, r.AidNeeded, r.PeopleAffected,
        r.Urgency, r.Status, r.Latitude, r.Longitude, r.CrisisEventId,
        r.CreatedAt, requestedByName ?? r.RequestedByUser?.FullName);
}

public record RequestListPageDto(
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages,
    IReadOnlyList<AssistanceRequestResponseDto> Items);
