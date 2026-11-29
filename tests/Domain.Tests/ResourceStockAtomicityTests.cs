using Domain.Entities;
using Domain.Enums;
using Infrastructure.Persistence;
using Infrastructure.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Domain.Tests;

public class ResourceStockAtomicityTests
{
    [Fact]
    public async Task TryAddStockAsync_IncreasesStockAtomically()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection).Options;

        var resourceId = Guid.NewGuid();
        await using (var setup = new AppDbContext(options))
        {
            await setup.Database.EnsureCreatedAsync();
            var resource = CreateResource(resourceId, 20);
            setup.Resources.Add(resource);
            await setup.SaveChangesAsync();
        }

        await using (var context = new AppDbContext(options))
        {
            var repository = new Phase3Repository(context);
            Assert.True(await repository.TryAddStockAsync(resourceId, 15));
        }

        await using (var verify = new AppDbContext(options))
        {
            var resource = await verify.Resources.AsNoTracking()
                .SingleAsync(x => x.Id == resourceId);
            Assert.Equal(35, resource.QuantityAvailable);
        }
    }

    [Fact]
    public async Task TryDispatchAsync_DoesNotAllowNegativeStock()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection).Options;
        var resourceId = Guid.NewGuid();

        await using (var setup = new AppDbContext(options))
        {
            await setup.Database.EnsureCreatedAsync();
            setup.Resources.Add(CreateResource(resourceId, 8));
            await setup.SaveChangesAsync();
        }

        await using (var context = new AppDbContext(options))
        {
            var repository = new Phase3Repository(context);
            Assert.False(await repository.TryDispatchAsync(resourceId, 9));
            Assert.False(await repository.TryDispatchAsync(resourceId, 0));
        }

        await using (var verify = new AppDbContext(options))
        {
            var resource = await verify.Resources.AsNoTracking()
                .SingleAsync(x => x.Id == resourceId);
            Assert.Equal(8, resource.QuantityAvailable);
        }
    }

    [Fact]
    public async Task TryAddStockAsync_RejectsOverflowAndInvalidQuantity()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection).Options;
        var resourceId = Guid.NewGuid();

        await using (var setup = new AppDbContext(options))
        {
            await setup.Database.EnsureCreatedAsync();
            setup.Resources.Add(CreateResource(resourceId, int.MaxValue - 2));
            await setup.SaveChangesAsync();
        }

        await using (var context = new AppDbContext(options))
        {
            var repository = new Phase3Repository(context);
            Assert.False(await repository.TryAddStockAsync(resourceId, 3));
            Assert.False(await repository.TryAddStockAsync(resourceId, 0));
            Assert.False(await repository.TryAddStockAsync(resourceId, -1));
        }

        await using (var verify = new AppDbContext(options))
        {
            var resource = await verify.Resources.AsNoTracking()
                .SingleAsync(x => x.Id == resourceId);
            Assert.Equal(int.MaxValue - 2, resource.QuantityAvailable);
        }
    }

    private static Resource CreateResource(Guid id, int stock)
    {
        var resource = new Resource
        {
            Id = id,
            Name = "Test resource",
            Category = ResourceCategory.Food,
            Unit = "boxes"
        };
        resource.AddStock(stock);
        return resource;
    }
}
