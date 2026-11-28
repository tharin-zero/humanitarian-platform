namespace Domain.Entities;

public class ShelterFacility
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ShelterId { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsAccessible { get; set; }
}
