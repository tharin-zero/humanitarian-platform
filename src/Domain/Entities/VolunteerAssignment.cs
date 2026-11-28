using Domain.Enums;
namespace Domain.Entities;
public class VolunteerAssignment
{
    public Guid Id { get; set; }
    public Guid VolunteerId { get; set; }
    public Volunteer? Volunteer { get; set; }
    public Guid CrisisEventId { get; set; }
    public CrisisEvent? CrisisEvent { get; set; }
    public Guid? OrganisationId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string OperationalArea { get; set; } = string.Empty;
    public DateTime StartsAt { get; set; }
    public DateTime EndsAt { get; set; }
    public VolunteerAssignmentStatus Status { get; set; } = VolunteerAssignmentStatus.Offered;
    public Guid AssignedByUserId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? AcceptedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public Guid? VerifiedByUserId { get; set; }
    public DateTime? VerifiedAt { get; set; }
    public string? CompletionNotes { get; set; }
}
