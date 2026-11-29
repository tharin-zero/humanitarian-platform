namespace Domain.Entities;

public class DonationAllocation
{
    public Guid Id { get; set; }
    public Guid DonationId { get; set; }
    public Guid? CrisisEventId { get; set; }
    public Guid? ShelterId { get; set; }
    public decimal? Amount { get; set; }
    public decimal? Quantity { get; set; }
    public string? Notes { get; set; }
    public Guid AllocatedByUserId { get; set; }
    public DateTime AllocatedAt { get; set; } = DateTime.UtcNow;

    public Donation? Donation { get; set; }
}