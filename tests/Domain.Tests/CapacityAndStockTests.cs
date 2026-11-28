using Domain.Entities;
using Domain.Enums;
using Xunit;

namespace Domain.Tests;

public class CapacityAndStockTests
{
    [Fact]
    public void Shelter_Admit_UpdatesOccupancyAndPreventsOverCapacity()
    {
        var shelter = new Shelter { Capacity = 10, IsOpen = true };

        Assert.True(shelter.CanAccommodate(6));
        shelter.Admit(6);

        Assert.Equal(6, shelter.CurrentOccupancy);
        Assert.False(shelter.CanAccommodate(5));
        Assert.Throws<InvalidOperationException>(() => shelter.Admit(5));
    }

    [Fact]
    public void Resource_Allocate_DecreasesStockAndPreventsNegativeStock()
    {
        var resource = new Resource { Category = ResourceCategory.Food };
        resource.AddStock(10);

        resource.Allocate(7);

        Assert.Equal(3, resource.QuantityAvailable);
        Assert.Throws<InvalidOperationException>(() => resource.Allocate(4));
    }
}
