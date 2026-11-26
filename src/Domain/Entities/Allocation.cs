namespace Domain.Entities;

public class Allocation
{
    public Guid Id { get; set; }

    public Guid AssistanceRequestId { get; set; }
    public AssistanceRequest? AssistanceRequest { get; set; }

    // exactly one of these two is filled in
    public Guid? ShelterId { get; set; }
    public Shelter? Shelter { get; set; }
    public Guid? ResourceId { get; set; }
    public Resources? Resource { get; set; }

    public int Quantity { get; set; }
    public Guid AllocatedByUserId { get; set; }
    public DateTime AllocatedAt { get; set; }

    public bool HasValidTarget => (ShelterId is null) != (ResourceId is null);

}