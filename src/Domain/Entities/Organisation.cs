using Domain.Enums;

namespace Domain.Entities;

public class Organisation
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public OrganisationType Type { get; set; }

    public string? RegistrationNumber { get; set; }

    public string ContactEmail { get; set; } = string.Empty;

    public string? ContactPhone { get; set; }

    public string Address { get; set; } = string.Empty;

    public Guid CreatedByUserId { get; set; }

    public OrganisationStatus Status { get; set; } = OrganisationStatus.Pending;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }
}