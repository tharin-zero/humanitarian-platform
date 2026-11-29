using Domain.Entities;
using Domain.Enums;
using Infrastructure.Persistence;
using Infrastructure.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Domain.Tests;

public class ShelterCapacityAtomicityTests
{
    [Fact]
    public async Task TryAdmitAsync_RespectsCapacityAndAvailability()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(connection).Options;
        var id = Guid.NewGuid();

        await using (var setup = new AppDbContext(options))
        {
            await setup.Database.EnsureCreatedAsync();
            setup.Shelters.Add(new Shelter
            {
                Id = id, Name = "Test shelter", Address = "Test",
                Capacity = 10, Availability = ShelterAvailability.Available
            });
            await setup.SaveChangesAsync();
        }

        await using (var context = new AppDbContext(options))
        {
            var repo = new ShelterRepository(context);
            Assert.True(await repo.TryAdmitAsync(id, 7));
            Assert.False(await repo.TryAdmitAsync(id, 4));
        }

        await using (var verify = new AppDbContext(options))
        {
            var shelter = await verify.Shelters.SingleAsync(x => x.Id == id);
            Assert.Equal(7, shelter.CurrentOccupancy);
            shelter.Availability = ShelterAvailability.TemporarilyClosed;
            await verify.SaveChangesAsync();
        }

        await using (var context = new AppDbContext(options))
        {
            var repo = new ShelterRepository(context);
            Assert.False(await repo.TryAdmitAsync(id, 1));
        }
    }

    [Fact]
    public async Task TryUpdateShelterAsync_RejectsCapacityBelowCurrentOccupancy()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(connection).Options;
        var id = Guid.NewGuid();

        await using (var setup = new AppDbContext(options))
        {
            await setup.Database.EnsureCreatedAsync();
            var shelter = new Shelter
            {
                Id = id, Name = "Original", Address = "Test", Capacity = 10
            };
            shelter.Admit(6);
            setup.Shelters.Add(shelter);
            await setup.SaveChangesAsync();
        }

        await using (var context = new AppDbContext(options))
        {
            var repo = new Phase3Repository(context);
            var shelter = await repo.GetShelterAsync(id);
            Assert.NotNull(shelter);
            shelter!.Name = "Should not save";
            shelter.Capacity = 5;
            Assert.False(await repo.TryUpdateShelterAsync(shelter));
        }

        await using (var verify = new AppDbContext(options))
        {
            var shelter = await verify.Shelters.SingleAsync(x => x.Id == id);
            Assert.Equal("Original", shelter.Name);
            Assert.Equal(10, shelter.Capacity);
            Assert.Equal(6, shelter.CurrentOccupancy);
        }
    }

    [Fact]
    public async Task TryUpdateShelterAsync_AllowsCapacityAtCurrentOccupancy()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(connection).Options;
        var id = Guid.NewGuid();

        await using (var setup = new AppDbContext(options))
        {
            await setup.Database.EnsureCreatedAsync();
            var shelter = new Shelter
            {
                Id = id, Name = "Original", Address = "Test", Capacity = 10
            };
            shelter.Admit(6);
            setup.Shelters.Add(shelter);
            await setup.SaveChangesAsync();
        }

        await using (var context = new AppDbContext(options))
        {
            var repo = new Phase3Repository(context);
            var shelter = await repo.GetShelterAsync(id);
            Assert.NotNull(shelter);
            shelter!.Capacity = 6;
            shelter.Name = "Updated";
            Assert.True(await repo.TryUpdateShelterAsync(shelter));
        }

        await using (var verify = new AppDbContext(options))
        {
            var shelter = await verify.Shelters.SingleAsync(x => x.Id == id);
            Assert.Equal("Updated", shelter.Name);
            Assert.Equal(6, shelter.Capacity);
            Assert.Equal(6, shelter.CurrentOccupancy);
        }
    }
}
