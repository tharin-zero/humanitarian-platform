using Domain.Enums;
namespace Domain.Entities;
public class DonationCampaign
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Guid? CrisisEventId { get; set; }
    public decimal? MonetaryTarget { get; set; }
    public string Currency { get; set; } = "LKR";
    public DonationCampaignStatus Status { get; set; } = DonationCampaignStatus.Draft;
    public DateTime StartsAt { get; set; }
    public DateTime? EndsAt { get; set; }
    public Guid CreatedByUserId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
