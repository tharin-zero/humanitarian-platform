
using Domain.Enums;

namespace Domain.Entities;

public class Donation
{
    public Guid Id { get; set; }
    public Guid DonorId { get; set; }
    public Guid? CampaignId { get; set; }
    public Guid? CrisisEventId { get; set; }
    public DonationType Type { get; set; }
    public DonationStatus Status { get; set; } = DonationStatus.Pledged;
    public decimal? Amount { get; set; }
    public string? Currency { get; set; }
    public string? MaterialName { get; set; }
    public string? Unit { get; set; }
    public decimal? Quantity { get; set; }
    public string? Condition { get; set; }
    public string? PaymentReference { get; set; }
    public string? Notes { get; set; }
    public Guid RecordedByUserId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ReceivedAt { get; set; }

    public Donor? Donor { get; set; }
    public ICollection<DonationAllocation> Allocations { get; set; } = new List<DonationAllocation>();
}
