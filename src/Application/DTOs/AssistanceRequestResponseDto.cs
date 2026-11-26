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
    DateTime CreatedAt)
{
    public static AssistanceRequestResponseDto From(AssistanceRequest r) => new(
        r.Id, r.Title, r.Description, r.AidNeeded, r.PeopleAffected,
        r.Urgency, r.Status, r.Latitude, r.Longitude, r.CrisisEventId, r.CreatedAt);
}
