using System.ComponentModel.DataAnnotations;
using Domain.Enums;
namespace Application.DTOs;
public sealed record VolunteerProfileDto(Guid Id, Guid UserId, string FullName, string Email, Guid? OrganisationId, string Phone, string Address, string EmergencyContactName, string EmergencyContactPhone, string? Notes, VolunteerStatus Status, List<VolunteerSkillDto> Skills, List<VolunteerAvailabilityDto> Availability, DateTime CreatedAt);
public sealed record VolunteerSkillDto(Guid Id, string Name, string? Proficiency);
public sealed record VolunteerAvailabilityDto(Guid Id, DateTime AvailableFrom, DateTime AvailableTo, string? OperationalArea, string? Notes);
public sealed class CreateVolunteerProfileDto
{
    [Required, StringLength(30, MinimumLength=7)] public string Phone { get; set; } = string.Empty;
    [Required, StringLength(500, MinimumLength=5)] public string Address { get; set; } = string.Empty;
    [Required, StringLength(120)] public string EmergencyContactName { get; set; } = string.Empty;
    [Required, StringLength(30, MinimumLength=7)] public string EmergencyContactPhone { get; set; } = string.Empty;
    public Guid? OrganisationId { get; set; }
    [StringLength(1000)] public string? Notes { get; set; }
    public List<CreateVolunteerSkillDto> Skills { get; set; } = new();
}
public sealed class UpdateVolunteerProfileDto : CreateVolunteerProfileDto { }
public sealed class CreateVolunteerSkillDto
{
    [Required, StringLength(80, MinimumLength=2)] public string Name { get; set; } = string.Empty;
    [StringLength(40)] public string? Proficiency { get; set; }
}
public sealed class SetVolunteerStatusDto { public VolunteerStatus Status { get; set; } }
public sealed class SetVolunteerAvailabilityDto
{
    public DateTime AvailableFrom { get; set; }
    public DateTime AvailableTo { get; set; }
    [StringLength(150)] public string? OperationalArea { get; set; }
    [StringLength(500)] public string? Notes { get; set; }
}
public sealed class CreateVolunteerAssignmentDto
{
    [Required, StringLength(150, MinimumLength=3)] public string Title { get; set; } = string.Empty;
    [Required, StringLength(2000, MinimumLength=5)] public string Description { get; set; } = string.Empty;
    public Guid CrisisEventId { get; set; }
    public Guid? OrganisationId { get; set; }
    [Required, StringLength(150, MinimumLength=2)] public string OperationalArea { get; set; } = string.Empty;
    public DateTime StartsAt { get; set; }
    public DateTime EndsAt { get; set; }
}
public sealed class CompleteVolunteerAssignmentDto { [StringLength(1000)] public string? CompletionNotes { get; set; } }
public sealed record VolunteerAssignmentResponseDto(Guid Id, Guid VolunteerId, string VolunteerName, Guid CrisisEventId, string CrisisName, Guid? OrganisationId, string Title, string Description, string OperationalArea, DateTime StartsAt, DateTime EndsAt, VolunteerAssignmentStatus Status, Guid AssignedByUserId, DateTime CreatedAt, DateTime? AcceptedAt, DateTime? CompletedAt, Guid? VerifiedByUserId, DateTime? VerifiedAt, string? CompletionNotes);
