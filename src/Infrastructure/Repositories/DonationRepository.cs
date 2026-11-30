using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
namespace Infrastructure.Repositories;
public class DonationRepository : IDonationRepository
{
 private readonly AppDbContext _db;
 public DonationRepository(AppDbContext db)=>_db=db;
 public Task<Donor?> GetDonorAsync(Guid id)=>_db.Donors.FirstOrDefaultAsync(x=>x.Id==id);
 public Task<Donor?> GetDonorByUserAsync(Guid id)=>_db.Donors.FirstOrDefaultAsync(x=>x.UserId==id);
 public async Task AddDonorAsync(Donor x){_db.Donors.Add(x);await _db.SaveChangesAsync();}
 public Task<List<Donor>> GetDonorsAsync()=>_db.Donors.AsNoTracking().OrderBy(x=>x.Name).ToListAsync();
 public Task<DonationCampaign?> GetCampaignAsync(Guid id)=>_db.DonationCampaigns.FirstOrDefaultAsync(x=>x.Id==id);
  public Task<List<DonationCampaign>> GetCampaignsAsync()=>_db.DonationCampaigns.AsNoTracking().OrderByDescending(x=>x.CreatedAt).ToListAsync();
  public async Task<Dictionary<Guid, CampaignTotals>> GetCampaignTotalsAsync()
  {
    var donations = await _db.Donations.AsNoTracking()
      .Where(x => x.CampaignId != null)
      .GroupBy(x => x.CampaignId!.Value)
      .Select(g => new
      {
        CampaignId = g.Key,
        Received = g.Where(x => x.Type == DonationType.Monetary && x.Status == DonationStatus.Received)
          .Sum(x => (decimal?)x.Amount) ?? 0m,
        Pledged = g.Where(x => x.Type == DonationType.Monetary && x.Status == DonationStatus.Pledged)
          .Sum(x => (decimal?)x.Amount) ?? 0m,
        Count = g.Count()
      }).ToListAsync();
    var allocations = await _db.DonationAllocations.AsNoTracking()
      .Join(_db.Donations.AsNoTracking().Where(x => x.CampaignId != null),
        a => a.DonationId, d => d.Id,
        (a, d) => new { d.CampaignId, a.Amount })
      .GroupBy(x => x.CampaignId!.Value)
      .Select(g => new { CampaignId = g.Key, Allocated = g.Sum(x => x.Amount ?? 0m) })
      .ToListAsync();
    var allocatedById = allocations.ToDictionary(x => x.CampaignId, x => x.Allocated);
    return donations.ToDictionary(
      x => x.CampaignId,
      x => new CampaignTotals(x.Received, x.Pledged,
        allocatedById.GetValueOrDefault(x.CampaignId), x.Count));
  }
  public Task<string?> GetCrisisNameAsync(Guid id)=>_db.CrisisEvents.AsNoTracking().Where(x=>x.Id==id).Select(x=>(string?)x.Name).FirstOrDefaultAsync();
  public Task<string?> GetShelterNameAsync(Guid id)=>_db.Shelters.AsNoTracking().Where(x=>x.Id==id).Select(x=>(string?)x.Name).FirstOrDefaultAsync();
 public async Task AddCampaignAsync(DonationCampaign x){_db.DonationCampaigns.Add(x);await _db.SaveChangesAsync();}
 public async Task SaveCampaignAsync(DonationCampaign x)=>await _db.SaveChangesAsync();
 public Task<Donation?> GetDonationAsync(Guid id)=>_db.Donations.Include(x=>x.Allocations).Include(x=>x.Donor).FirstOrDefaultAsync(x=>x.Id==id);
 public Task<List<Donation>> GetDonationsAsync(Guid? donorId,Guid? campaignId,DonationStatus? status){var q=_db.Donations.AsNoTracking().Include(x=>x.Allocations).Include(x=>x.Donor).AsQueryable();if(donorId.HasValue)q=q.Where(x=>x.DonorId==donorId);if(campaignId.HasValue)q=q.Where(x=>x.CampaignId==campaignId);if(status.HasValue)q=q.Where(x=>x.Status==status);return q.OrderByDescending(x=>x.CreatedAt).ToListAsync();}
 public async Task AddDonationAsync(Donation x){_db.Donations.Add(x);await _db.SaveChangesAsync();}
 public async Task SaveDonationAsync(Donation x)=>await _db.SaveChangesAsync();
 public async Task AddAllocationAsync(DonationAllocation x){_db.DonationAllocations.Add(x);await _db.SaveChangesAsync();}
 public Task<List<DonationAllocation>> GetAllocationsAsync(Guid id)=>_db.DonationAllocations.AsNoTracking().Where(x=>x.DonationId==id).OrderBy(x=>x.AllocatedAt).ToListAsync();
 public Task<bool> CrisisExistsAsync(Guid id)=>_db.CrisisEvents.AnyAsync(x=>x.Id==id);
 public Task<bool> ShelterExistsAsync(Guid id)=>_db.Shelters.AnyAsync(x=>x.Id==id);
}
