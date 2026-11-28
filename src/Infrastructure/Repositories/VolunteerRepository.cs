using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
namespace Infrastructure.Repositories;
public class VolunteerRepository : IVolunteerRepository
{
 private readonly AppDbContext _db;
 public VolunteerRepository(AppDbContext db) => _db=db;
 public Task<Volunteer?> GetByUserIdAsync(Guid userId) => _db.Volunteers.Include(v=>v.User).Include(v=>v.Skills).Include(v=>v.Availability).FirstOrDefaultAsync(v=>v.UserId==userId);
 public Task<Volunteer?> GetByIdAsync(Guid id) => _db.Volunteers.Include(v=>v.User).Include(v=>v.Skills).Include(v=>v.Availability).FirstOrDefaultAsync(v=>v.Id==id);
 public Task<List<Volunteer>> GetVolunteersAsync(VolunteerStatus? status) { var q=_db.Volunteers.AsNoTracking().Include(v=>v.User).Include(v=>v.Skills).Include(v=>v.Availability).AsQueryable(); if(status.HasValue) q=q.Where(v=>v.Status==status.Value); return q.OrderBy(v=>v.CreatedAt).ToListAsync(); }
 public async Task AddVolunteerAsync(Volunteer v) { _db.Volunteers.Add(v); await _db.SaveChangesAsync(); }
 public async Task SaveVolunteerAsync(Volunteer v) { await _db.SaveChangesAsync(); }
 public Task<VolunteerAvailability?> GetAvailabilityAsync(Guid id,Guid volunteerId)=>_db.VolunteerAvailabilities.FirstOrDefaultAsync(a=>a.Id==id&&a.VolunteerId==volunteerId);
 public async Task AddAvailabilityAsync(VolunteerAvailability a){_db.VolunteerAvailabilities.Add(a);await _db.SaveChangesAsync();}
 public async Task DeleteAvailabilityAsync(VolunteerAvailability a){_db.VolunteerAvailabilities.Remove(a);await _db.SaveChangesAsync();}
 public Task<bool> HasOverlappingAvailabilityAsync(Guid id,DateTime from,DateTime to,Guid? excludingId=null)=>_db.VolunteerAvailabilities.AnyAsync(a=>a.VolunteerId==id&&(!excludingId.HasValue||a.Id!=excludingId.Value)&&a.AvailableFrom<to&&from<a.AvailableTo);
 public Task<bool> HasConflictingAssignmentAsync(Guid id,DateTime from,DateTime to,Guid? excludingId=null)=>_db.VolunteerAssignments.AnyAsync(a=>a.VolunteerId==id&&(!excludingId.HasValue||a.Id!=excludingId.Value)&&a.StartsAt<to&&from<a.EndsAt&&a.Status!=VolunteerAssignmentStatus.Rejected&&a.Status!=VolunteerAssignmentStatus.Cancelled);
 public Task<VolunteerAssignment?> GetAssignmentAsync(Guid id)=>_db.VolunteerAssignments.Include(a=>a.Volunteer).ThenInclude(v=>v!.User).Include(a=>a.CrisisEvent).FirstOrDefaultAsync(a=>a.Id==id);
 public Task<List<VolunteerAssignment>> GetAssignmentsAsync(Guid? volunteerId,VolunteerAssignmentStatus? status){var q=_db.VolunteerAssignments.AsNoTracking().Include(a=>a.Volunteer).ThenInclude(v=>v!.User).Include(a=>a.CrisisEvent).AsQueryable();if(volunteerId.HasValue)q=q.Where(a=>a.VolunteerId==volunteerId);if(status.HasValue)q=q.Where(a=>a.Status==status);return q.OrderByDescending(a=>a.StartsAt).ToListAsync();}
 public async Task AddAssignmentAsync(VolunteerAssignment a){_db.VolunteerAssignments.Add(a);await _db.SaveChangesAsync();}
 public async Task SaveAssignmentAsync(VolunteerAssignment a){await _db.SaveChangesAsync();}
 public Task<bool> CrisisExistsAndActiveAsync(Guid id)=>_db.CrisisEvents.AnyAsync(c=>c.Id==id&&c.IsActive);
 public Task<bool> OrganisationExistsAsync(Guid id)=>_db.Organisations.AnyAsync(o=>o.Id==id);
}
