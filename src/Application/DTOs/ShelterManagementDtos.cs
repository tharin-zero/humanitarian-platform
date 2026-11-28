using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Application.DTOs;

public class CreateShelterDto
{
    [Required, StringLength(150, MinimumLength = 2)] public string Name { get; set; } = string.Empty;
    [Required, StringLength(500)] public string Address { get; set; } = string.Empty;
    [Range(-90, 90)] public double Latitude { get; set; }
    [Range(-180, 180)] public double Longitude { get; set; }
    [Range(1, 100000)] public int Capacity { get; set; }
    public ShelterAvailability Availability { get; set; } = ShelterAvailability.Available;
    public bool WheelchairAccessible { get; set; }
    public List<string> Facilities { get; set; } = new();
}

public sealed class UpdateShelterDto : CreateShelterDto { }

public sealed class ShelterResponseDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public int Capacity { get; set; }
    public int CurrentOccupancy { get; set; }
    public int AvailableSpaces { get; set; }
    public ShelterAvailability Availability { get; set; }
    public bool WheelchairAccessible { get; set; }
    public List<string> Facilities { get; set; } = new();
}

public sealed class SetShelterAvailabilityDto
{
    public ShelterAvailability Availability { get; set; }
}

public class CreateResourceDto
{
    [Required, StringLength(150, MinimumLength = 2)] public string Name { get; set; } = string.Empty;
    public ResourceCategory Category { get; set; }
    [Required, StringLength(30)] public string Unit { get; set; } = string.Empty;
    [Range(0, 100000000)] public int OpeningQuantity { get; set; }
    [Range(-90, 90)] public double Latitude { get; set; }
    [Range(-180, 180)] public double Longitude { get; set; }
    [StringLength(500)] public string StorageLocation { get; set; } = string.Empty;
    [Range(0, 100000000)] public int ReorderLevel { get; set; }
}

public sealed class UpdateResourceDto : CreateResourceDto { }

public sealed class ResourceResponseDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public ResourceCategory Category { get; set; }
    public string Unit { get; set; } = string.Empty;
    public int QuantityAvailable { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string StorageLocation { get; set; } = string.Empty;
    public int ReorderLevel { get; set; }
    public bool IsLowStock { get; set; }
}

public sealed class ResourceStockOperationDto
{
    [Range(1, 100000000)] public int Quantity { get; set; }
    [Required, StringLength(300, MinimumLength = 3)] public string Reason { get; set; } = string.Empty;
}

public sealed class DispatchResourceDto : ResourceStockOperationDto
{
    public Guid? AssistanceRequestId { get; set; }
}
