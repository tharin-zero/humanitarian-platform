using Domain.Entities;
using Domain.Enums;
namespace Application.Interfaces;
public interface IDonationRepository
{
 Task<Donor?> GetDonorAsync(Guid id);
 Task<Donor?> GetDonorByUserAsync(Guid userId);
 Task AddDonorAsync(Donor donor);
 Task<List<Donor>> GetDonorsAsync();
 Task<DonationCampaign?> GetCampaignAsync(Guid id);
 Task<List<DonationCampaign>> GetCampaignsAsync();
 Task AddCampaignAsync(DonationCampaign campaign);
 Task SaveCampaignAsync(DonationCampaign campaign);
 Task<Donation?> GetDonationAsync(Guid id);
 Task<List<Donation>> GetDonationsAsync(Guid? donorId, Guid? campaignId, DonationStatus? status);
 Task AddDonationAsync(Donation donation);
 Task SaveDonationAsync(Donation donation);
 Task AddAllocationAsync(DonationAllocation allocation);
 Task<List<DonationAllocation>> GetAllocationsAsync(Guid donationId);
 Task<bool> CrisisExistsAsync(Guid id);
 Task<bool> ShelterExistsAsync(Guid id);
}
