
using Application.Interfaces;
using Application.Services;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Persistence;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Domain.Tests;

public class SqlServerAllocationConcurrencyTests
{
    private static readonly Guid TestUserId =
        Guid.Parse("11111111-1111-1111-1111-111111111111");

    private static readonly Guid TestCrisisId =
        Guid.Parse("22222222-2222-2222-2222-222222222222");

    [SqlServerFact]
    public async Task ConcurrentShelterAllocations_CannotExceedCapacity()
    {
        var options = await ResetDatabaseAsync();

        var shelterId = Guid.NewGuid();
        var request1Id = Guid.NewGuid();
        var request2Id = Guid.NewGuid();

        const int availableSpaces = 10;
        const int peoplePerRequest = 7;

        await using (var context = new AppDbContext(options))
        {
            context.Shelters.Add(new Shelter
            {
                Id = shelterId,
                Name = "Concurrency Test Shelter",
                Address = "Test Address",
                Latitude = 6.9271,
                Longitude = 79.8612,
                Capacity = availableSpaces,
                IsOpen = true
            });

            context.AssistanceRequests.Add(
                CreateApprovedRequest(request1Id, peoplePerRequest));

            context.AssistanceRequests.Add(
                CreateApprovedRequest(request2Id, peoplePerRequest));

            await context.SaveChangesAsync();
        }

        var results = await Task.WhenAll(
            AttemptShelterAllocationAsync(options, request1Id),
            AttemptShelterAllocationAsync(options, request2Id));

        Assert.Equal(1, results.Count(result => result));

        await using (var verificationContext = new AppDbContext(options))
        {
            var shelter = await verificationContext.Shelters
                .AsNoTracking()
                .SingleAsync(s => s.Id == shelterId);

            var allocations = await verificationContext.Allocations
                .AsNoTracking()
                .Where(a => a.ShelterId == shelterId)
                .ToListAsync();

            Assert.Equal(peoplePerRequest, shelter.CurrentOccupancy);
            Assert.Single(allocations);
            Assert.True(shelter.CurrentOccupancy <= shelter.Capacity);
        }
    }

    [SqlServerFact]
    public async Task ConcurrentResourceAllocations_CannotExceedAvailableStock()
    {
        var options = await ResetDatabaseAsync();

        var resourceId = Guid.NewGuid();
        var request1Id = Guid.NewGuid();
        var request2Id = Guid.NewGuid();

        const int availableStock = 10;
        const int quantityPerRequest = 7;

        await using (var context = new AppDbContext(options))
        {
            var resource = new Resource
            {
                Id = resourceId,
                Name = "Concurrency Test Food",
                Category = ResourceCategory.Food,
                Unit = "boxes",
                Latitude = 6.9271,
                Longitude = 79.8612
            };

            resource.AddStock(availableStock);

            context.Resources.Add(resource);

            context.AssistanceRequests.Add(
                CreateApprovedRequest(request1Id, quantityPerRequest));

            context.AssistanceRequests.Add(
                CreateApprovedRequest(request2Id, quantityPerRequest));

            await context.SaveChangesAsync();
        }

        var results = await Task.WhenAll(
            AttemptResourceAllocationAsync(options, request1Id),
            AttemptResourceAllocationAsync(options, request2Id));

        Assert.Equal(1, results.Count(result => result));

        await using (var verificationContext = new AppDbContext(options))
        {
            var resource = await verificationContext.Resources
                .AsNoTracking()
                .SingleAsync(r => r.Id == resourceId);

            var allocations = await verificationContext.Allocations
                .AsNoTracking()
                .Where(a => a.ResourceId == resourceId)
                .ToListAsync();

            Assert.Equal(
                availableStock - quantityPerRequest,
                resource.QuantityAvailable);

            Assert.Single(allocations);
            Assert.True(resource.QuantityAvailable >= 0);
        }
    }

    [SqlServerFact]
    public async Task DemoteLastActiveAdmin_ShouldThrow()
    {
        var options = await ResetDatabaseAsync();
        var adminId = Guid.NewGuid();

        await using (var context = new AppDbContext(options))
        {
            context.Users.Add(new User
            {
                Id = adminId,
                FullName = "Only Admin",
                Email = "onlyadmin@test.local",
                PasswordHash = "test-hash",
                Role = UserRole.Admin,
                IsActive = true
            });

            await context.SaveChangesAsync();
        }

        await using (var context = new AppDbContext(options))
        {
            var repository = new UserRepository(context);

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => repository.ChangeRoleSafelyAsync(
                    adminId,
                    UserRole.Citizen));
        }

        await using (var context = new AppDbContext(options))
        {
            var admin = await context.Users
                .AsNoTracking()
                .SingleAsync(u => u.Id == adminId);

            Assert.Equal(UserRole.Admin, admin.Role);
        }
    }

    [SqlServerFact]
    public async Task DemoteAdmin_WhenAnotherActiveAdminExists_ShouldSucceed()
    {
        var options = await ResetDatabaseAsync();

        var admin1Id = Guid.NewGuid();
        var admin2Id = Guid.NewGuid();

        await using (var context = new AppDbContext(options))
        {
            context.Users.AddRange(
                new User
                {
                    Id = admin1Id,
                    FullName = "Admin One",
                    Email = "admin1@test.local",
                    PasswordHash = "test-hash",
                    Role = UserRole.Admin,
                    IsActive = true
                },
                new User
                {
                    Id = admin2Id,
                    FullName = "Admin Two",
                    Email = "admin2@test.local",
                    PasswordHash = "test-hash",
                    Role = UserRole.Admin,
                    IsActive = true
                });

            await context.SaveChangesAsync();
        }

        await using (var context = new AppDbContext(options))
        {
            var repository = new UserRepository(context);

            var updated = await repository.ChangeRoleSafelyAsync(
                admin1Id,
                UserRole.Citizen);

            Assert.NotNull(updated);
            Assert.Equal(UserRole.Citizen, updated.Role);
        }

        await using (var context = new AppDbContext(options))
        {
            var remainingAdmin = await context.Users
                .AsNoTracking()
                .SingleAsync(u => u.Id == admin2Id);

            Assert.Equal(UserRole.Admin, remainingAdmin.Role);
            Assert.True(remainingAdmin.IsActive);
        }
    }

    [SqlServerFact]
    public async Task InactiveAdmin_ShouldNotCountAsRemainingAdmin()
    {
        var options = await ResetDatabaseAsync();
        var activeAdminId = Guid.NewGuid();

        await using (var context = new AppDbContext(options))
        {
            context.Users.AddRange(
                new User
                {
                    Id = activeAdminId,
                    FullName = "Active Admin",
                    Email = "activeadmin@test.local",
                    PasswordHash = "test-hash",
                    Role = UserRole.Admin,
                    IsActive = true
                },
                new User
                {
                    Id = Guid.NewGuid(),
                    FullName = "Inactive Admin",
                    Email = "inactiveadmin@test.local",
                    PasswordHash = "test-hash",
                    Role = UserRole.Admin,
                    IsActive = false
                });

            await context.SaveChangesAsync();
        }

        await using (var context = new AppDbContext(options))
        {
            var repository = new UserRepository(context);

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => repository.ChangeRoleSafelyAsync(
                    activeAdminId,
                    UserRole.Citizen));
        }
    }

    private static async Task<DbContextOptions<AppDbContext>>
        ResetDatabaseAsync()
    {
        var connectionString =
            Environment.GetEnvironmentVariable(
                "HUMANITARIAN_TEST_CONNECTION");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Set the HUMANITARIAN_TEST_CONNECTION environment variable first.");
        }

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer(connectionString)
            .Options;

        await using var context = new AppDbContext(options);

        // This test database is dedicated to concurrency tests.
        await context.Database.EnsureDeletedAsync();
        await context.Database.MigrateAsync();

        return options;
    }

    private static AssistanceRequest CreateApprovedRequest(
        Guid requestId,
        int peopleAffected)
    {
        var request = new AssistanceRequest
        {
            Id = requestId,
            Title = "Concurrency test request",
            Description = "Request used for allocation concurrency testing",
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

    private static async Task<bool> AttemptShelterAllocationAsync(
        DbContextOptions<AppDbContext> options,
        Guid requestId)
    {
        await using var context = new AppDbContext(options);

        var service = CreateAllocationService(context);

        try
        {
            var result = await service.AllocateShelterAsync(
                requestId,
                TestUserId);

            return result is not null;
        }
        catch (InvalidOperationException)
        {
            return false;
        }
    }

    private static async Task<bool> AttemptResourceAllocationAsync(
        DbContextOptions<AppDbContext> options,
        Guid requestId)
    {
        await using var context = new AppDbContext(options);

        var service = CreateAllocationService(context);

        try
        {
            var result = await service.AllocateResourceAsync(
                requestId,
                TestUserId);

            return result is not null;
        }
        catch (InvalidOperationException)
        {
            return false;
        }
    }

    private static AllocationService CreateAllocationService(
        AppDbContext context)
    {
        return new AllocationService(
            new AssistanceRequestRepository(context),
            new ShelterRepository(context),
            new ResourceRepository(context),
            new TestAllocationRepository(context),
            new TestAuditRepository(context),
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

    private sealed class TestAuditRepository : IAuditRepository
    {
        private readonly AppDbContext _context;

        public TestAuditRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(AuditEvent auditEvent)
        {
            _context.AuditEvents.Add(auditEvent);
            await _context.SaveChangesAsync();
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
