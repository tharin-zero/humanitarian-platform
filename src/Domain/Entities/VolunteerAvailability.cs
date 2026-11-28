namespace Domain.Entities;
public class VolunteerAvailability
{
    public Guid Id { get; set; }
    public Guid VolunteerId { get; set; }
    public DateTime AvailableFrom { get; set; }
    public DateTime AvailableTo { get; set; }
    public string? OperationalArea { get; set; }
    public string? Notes { get; set; }
}
