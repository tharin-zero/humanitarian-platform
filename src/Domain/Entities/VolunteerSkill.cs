namespace Domain.Entities;
public class VolunteerSkill
{
    public Guid Id { get; set; }
    public Guid VolunteerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Proficiency { get; set; }
}
