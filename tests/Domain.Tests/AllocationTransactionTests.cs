
using Application.Interfaces;
using Application.Services;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Persistence;
using Infrastructure.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Domain.Tests;

public class AllocationTransactionTests
{
    private static readonly Guid TestUserId =
        Guid.Parse("11111111-1111-1111-1111-111111111111");

    private static readonly Guid TestCrisisId =
        Guid.Parse("22222222-2222-2222-2222-222222222222");

    [Fact]
    public async Task AllocateShelterAsync_WhenAuditFails_RollsBackOccupancyAndAllocation()
    {
        await using var connection =
            new SqliteConnection("Data Source=:memory:");

        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        var requestId = Guid.NewGuid();
        var shelterId = Guid.NewGuid();

        const int initialOccupancy = 20;
        const int peopleAffected = 10;

        // Arrange
        await using (var setupContext = new AppDbContext(options))
        {
            await setupContext.Database.EnsureCreatedAsync();

            var request = CreateApprovedRequest(
                requestId,
                peopleAffected);

            var shelter = new Shelter
            {
                Id = shelterId,
                Name = "Test Shelter",
                Address = "Test Address",
                Latitude = 6.9271,
                Longitude = 79.8612,
                Capacity = 100,
                IsOpen = true
            };

            shelter.Admit(initialOccupancy);

            setupContext.AssistanceRequests.Add(request);
            setupContext.Shelters.Add(shelter);

            await setupContext.SaveChangesAsync();
        }

        // Act
        await using (var context = new AppDbContext(options))
        {
            var service = CreateAllocationService(context);

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => service.AllocateShelterAsync(
                    requestId,
                    TestUserId));
        }

        // Assert using a fresh context
        await using (var verificationContext = new AppDbContext(options))
        {
            var shelter = await verificationContext.Shelters
                .AsNoTracking()
                .SingleAsync(s => s.Id == shelterId);

            var allocations = await verificationContext.Allocations
                .AsNoTracking()
                .Where(a => a.AssistanceRequestId == requestId)
                .ToListAsync();

            Assert.Equal(initialOccupancy, shelter.CurrentOccupancy);
            Assert.Empty(allocations);
        }
    }

    [Fact]
    public async Task AllocateResourceAsync_WhenAuditFails_RollsBackStockAndAllocation()
    {
        await using var connection =
            new SqliteConnection("Data Source=:memory:");

        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        var requestId = Guid.NewGuid();
        var resourceId = Guid.NewGuid();

        const int initialStock = 100;
        const int quantityRequested = 10;

        // Arrange
        await using (var setupContext = new AppDbContext(options))
        {
            await setupContext.Database.EnsureCreatedAsync();

            var request = CreateApprovedRequest(
                requestId,
                quantityRequested);

            var resource = new Resource
            {
                Id = resourceId,
                Name = "Test Food Supply",
                Category = ResourceCategory.Food,
                Unit = "boxes",
                Latitude = 6.9271,
                Longitude = 79.8612
            };

            resource.AddStock(initialStock);

            setupContext.AssistanceRequests.Add(request);
            setupContext.Resources.Add(resource);

            await setupContext.SaveChangesAsync();
        }

        // Act
        await using (var context = new AppDbContext(options))
        {
            var service = CreateAllocationService(context);

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => service.AllocateResourceAsync(
                    requestId,
                    TestUserId));
        }

        // Assert using a fresh context
        await using (var verificationContext = new AppDbContext(options))
        {
            var resource = await verificationContext.Resources
                .AsNoTracking()
                .SingleAsync(r => r.Id == resourceId);

            var allocations = await verificationContext.Allocations
                .AsNoTracking()
                .Where(a => a.AssistanceRequestId == requestId)
                .ToListAsync();

            Assert.Equal(initialStock, resource.QuantityAvailable);
            Assert.Empty(allocations);
        }
    }

    private static AssistanceRequest CreateApprovedRequest(
        Guid requestId,
        int peopleAffected)
    {
        var request = new AssistanceRequest
        {
            Id = requestId,
            Title = "Test assistance request",
            Description = "Integration test request",
            AidNeeded = ResourceCategory.Food,
            PeopleAffected = peopleAffected,
            Latitude = 6.9271,
            Longitude = 79.8612,
            RequestedByUserId = TestUserId,
            CrisisEventId = TestCrisisId,
            CreatedAt = DateTime.UtcNow
        };

        request.ChangeStatus(RequestStatus.UnderReview);
        request.ChangeStatus(RequestStatus.Approved);

        return request;
    }

    private static AllocationService CreateAllocationService(
        AppDbContext context)
    {
        return new AllocationService(
            new AssistanceRequestRepository(context),
            new ShelterRepository(context),
            new ResourceRepository(context),
            new TestAllocationRepository(context),
            new FailingAuditRepository(),
            new FirstAvailableAllocationStrategy(),
            new UnitOfWork(context),
            new TestUserRepository());
    }

    private sealed class TestUserRepository : IUserRepository
    {
        public Task<User?> GetByIdAsync(Guid id)
        {
            return Task.FromResult<User?>(new User
            {
                Id = id,
                FullName = "Test Coordinator",
                Email = "coordinator@test.local",
                PasswordHash = "test-hash",
                Role = UserRole.Coordinator,
                IsActive = true
            });
        }

        public Task<User?> GetByEmailAsync(string email)
        {
            return Task.FromResult<User?>(null);
        }

        public Task AddAsync(User user)
        {
            throw new NotSupportedException();
        }

        public Task UpdateAsync(User user)
        {
            throw new NotSupportedException();
        }

        public Task<User?> ChangeRoleSafelyAsync(
            Guid targetUserId,
            UserRole newRole)
        {
            throw new NotSupportedException();
        }
    }

    private sealed class TestAllocationRepository
        : IAllocationRepository
    {
        private readonly AppDbContext _context;

        public TestAllocationRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Allocation allocation)
        {
            _context.Allocations.Add(allocation);
            await _context.SaveChangesAsync();
        }

        public Task<List<Allocation>> GetByRequestAsync(Guid requestId)
        {
            return _context.Allocations
                .Where(a => a.AssistanceRequestId == requestId)
                .ToListAsync();
        }
    }

    private sealed class FailingAuditRepository : IAuditRepository
    {
        public Task AddAsync(AuditEvent auditEvent)
        {
            throw new InvalidOperationException(
                "Simulated audit persistence failure.");
        }

        public Task<(List<AuditEvent> Items, int TotalCount)> GetPageAsync(
            int page,
            int pageSize,
            string? action,
            string? entityType,
            Guid? performedByUserId)
        {
            return Task.FromResult(
                (new List<AuditEvent>(), 0));
        }
    }

    private sealed class FirstAvailableAllocationStrategy
        : IAllocationStrategy
    {
        public Shelter? PickShelter(
            AssistanceRequest request,
            IReadOnlyList<Shelter> candidates)
        {
            return candidates.FirstOrDefault(
                s => s.CanAccommodate(request.PeopleAffected));
        }

        public Resource? PickResource(
            AssistanceRequest request,
            IReadOnlyList<Resource> candidates)
        {
            return candidates.FirstOrDefault(
                r => r.CanFulfill(request.PeopleAffected));
        }
    }
}
