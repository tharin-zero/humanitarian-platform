using Domain.Enums;
namespace Application.DTOs;
public record DonorDto(Guid Id, Guid? UserId, string Name, string Email, string? Phone, string? Address, DateTime CreatedAt);
public class CreateDonorDto { public string Name { get; set; } = ""; public string Email { get; set; } = ""; public string? Phone { get; set; } public string? Address { get; set; } }
public class CreateDonationCampaignDto { public string Name { get; set; } = ""; public string Description { get; set; } = ""; public Guid? CrisisEventId { get; set; } public decimal? MonetaryTarget { get; set; } public string Currency { get; set; } = "LKR"; public DateTime StartsAt { get; set; } public DateTime? EndsAt { get; set; } }
public class UpdateDonationCampaignStatusDto { public DonationCampaignStatus Status { get; set; } }
public record DonationCampaignDto(Guid Id,string Name,string Description,Guid? CrisisEventId,decimal? MonetaryTarget,string Currency,DonationCampaignStatus Status,DateTime StartsAt,DateTime? EndsAt,DateTime CreatedAt);
public class CreateDonationDto { public Guid DonorId { get; set; } public Guid? CampaignId { get; set; } public Guid? CrisisEventId { get; set; } public DonationType Type { get; set; } public decimal? Amount { get; set; } public string? Currency { get; set; } public string? MaterialName { get; set; } public string? Unit { get; set; } public decimal? Quantity { get; set; } public string? Condition { get; set; } public string? PaymentReference { get; set; } public string? Notes { get; set; } }
public class SetDonationStatusDto { public DonationStatus Status { get; set; } }
public class AllocateDonationDto { public Guid? CrisisEventId { get; set; } public Guid? ShelterId { get; set; } public decimal? Amount { get; set; } public decimal? Quantity { get; set; } public string? Notes { get; set; } }
public record DonationAllocationDto(Guid Id,Guid DonationId,Guid? CrisisEventId,Guid? ShelterId,decimal? Amount,decimal? Quantity,string? Notes,Guid AllocatedByUserId,DateTime AllocatedAt);
public record DonationDto(Guid Id,Guid DonorId,string DonorName,Guid? CampaignId,Guid? CrisisEventId,DonationType Type,DonationStatus Status,decimal? Amount,string? Currency,string? MaterialName,string? Unit,decimal? Quantity,string? Condition,string? PaymentReference,string? Notes,DateTime CreatedAt,DateTime? ReceivedAt,List<DonationAllocationDto> Allocations);
