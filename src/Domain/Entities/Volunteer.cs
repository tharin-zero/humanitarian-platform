using Domain.Enums;
namespace Domain.Entities;
public class Volunteer
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public User? User { get; set; }
    public Guid? OrganisationId { get; set; }
    public Organisation? Organisation { get; set; }
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string EmergencyContactName { get; set; } = string.Empty;
    public string EmergencyContactPhone { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public VolunteerStatus Status { get; set; } = VolunteerStatus.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public ICollection<VolunteerSkill> Skills { get; set; } = new List<VolunteerSkill>();
    public ICollection<VolunteerAvailability> Availability { get; set; } = new List<VolunteerAvailability>();
    public ICollection<VolunteerAssignment> Assignments { get; set; } = new List<VolunteerAssignment>();
}
