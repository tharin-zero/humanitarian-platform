using Domain.Entities;

namespace Application.DTOs;

public record AllocationResponseDto(
    Guid Id,
    Guid AssistanceRequestId,
    Guid? ShelterId,
    Guid? ResourceId,
    int Quantity,
    DateTime AllocatedAt,
    string? ShelterName = null,
    string? ResourceName = null,
    string? Unit = null)
{
    public static AllocationResponseDto From(Allocation a) => new(
        a.Id, a.AssistanceRequestId, a.ShelterId, a.ResourceId, a.Quantity, a.AllocatedAt,
        a.Shelter?.Name, a.Resource?.Name, a.Resource?.Unit);
}
