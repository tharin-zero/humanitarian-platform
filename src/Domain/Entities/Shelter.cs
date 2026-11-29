using Domain.Enums;

namespace Domain.Entities;

public class Shelter
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public int Capacity { get; set; }
    public int CurrentOccupancy { get; private set; }
    public bool IsOpen { get; set; } = true;
    public ShelterAvailability Availability { get; set; } = ShelterAvailability.Available;
    public bool WheelchairAccessible { get; set; }
    public List<ShelterFacility> Facilities { get; set; } = new();

    public int AvailableSpaces => Capacity - CurrentOccupancy;

    public bool CanAccommodate(int people)
    {
        return IsOpen && Availability == ShelterAvailability.Available && people > 0 && people <= AvailableSpaces;
    }

    public void Admit(int people)
    {
        if (!CanAccommodate(people))
            throw new InvalidOperationException("Shelter cannot accommodate this many people");

        CurrentOccupancy += people;    
    }
}