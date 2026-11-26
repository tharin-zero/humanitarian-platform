using Domain.Entities;

namespace Application.DTOs;

public record AllocationResponseDto(
    Guid Id,
    Guid AssistanceRequestId,
    Guid? ShelterId,
    Guid? ResourceId,
    int Quantity,
    DateTime AllocatedAt)
{
    public static AllocationResponseDto From(Allocation a) => new(
        a.Id, a.AssistanceRequestId, a.ShelterId, a.ResourceId, a.Quantity, a.AllocatedAt);
}
