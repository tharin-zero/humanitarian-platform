using Domain.Entities;
using Domain.Enums;
namespace Application.Interfaces;
public interface IVolunteerRepository
{
 Task<Volunteer?> GetByUserIdAsync(Guid userId);
 Task<Volunteer?> GetByIdAsync(Guid id);
 Task<List<Volunteer>> GetVolunteersAsync(VolunteerStatus? status);
 Task AddVolunteerAsync(Volunteer volunteer);
 Task SaveVolunteerAsync(Volunteer volunteer);
 Task<VolunteerAvailability?> GetAvailabilityAsync(Guid id, Guid volunteerId);
 Task AddAvailabilityAsync(VolunteerAvailability availability);
 Task DeleteAvailabilityAsync(VolunteerAvailability availability);
 Task<bool> HasOverlappingAvailabilityAsync(Guid volunteerId, DateTime from, DateTime to, Guid? excludingId = null);
 Task<bool> HasConflictingAssignmentAsync(Guid volunteerId, DateTime from, DateTime to, Guid? excludingId = null);
 Task<VolunteerAssignment?> GetAssignmentAsync(Guid id);
 Task<List<VolunteerAssignment>> GetAssignmentsAsync(Guid? volunteerId, VolunteerAssignmentStatus? status);
 Task AddAssignmentAsync(VolunteerAssignment assignment);
 Task SaveAssignmentAsync(VolunteerAssignment assignment);
 Task<bool> CrisisExistsAndActiveAsync(Guid crisisEventId);
 Task<bool> OrganisationExistsAsync(Guid organisationId);
}
