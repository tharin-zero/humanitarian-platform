using Domain.Enums;

namespace Domain.Entities;

public class ResourceMovement
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ResourceId { get; set; }
    public ResourceMovementType Type { get; set; }
    public int Quantity { get; set; }
    public string Reason { get; set; } = string.Empty;
    public Guid PerformedByUserId { get; set; }
    public Guid? AssistanceRequestId { get; set; }
    public DateTime OccurredAt { get; set; } = DateTime.UtcNow;
}
