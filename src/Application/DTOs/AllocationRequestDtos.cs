namespace Application.DTOs;

public class AllocateShelterDto
{
    public Guid? ShelterId { get; set; }
    public int? Quantity { get; set; }
}

public class AllocateResourceDto
{
    public Guid? ResourceId { get; set; }
    public int? Quantity { get; set; }
}
