
using Application.DTOs;
using Application.Interfaces;
using Application.Services;
using Domain.Entities;
using Domain.Enums;
using Xunit;

namespace Domain.Tests;

public class CrisisEventServiceTests
{
    private readonly FakeCrisisEventRepository _crises = new();
    private readonly FakeUserRepository _users = new();
    private readonly FakeAuditRepository _audit = new();
    private readonly FakeUnitOfWork _unitOfWork = new();

    private CrisisEventService CreateService()
    {
        return new CrisisEventService(
            _crises,
            _users,
            _audit,
            _unitOfWork);
    }

    private User AddUser(UserRole role, bool isActive = true)
    {
        var user = new User
        {
            Id = Guid.NewGuid(),
            FullName = "Test User",
            Email = $"{Guid.NewGuid()}@test.com",
            Role = role,
            IsActive = isActive
        };

        _users.Users.Add(user);
        return user;
    }

    private void AddInactiveCrisis()
    {
        _crises.Crises.Add(new CrisisEvent
        {
            Id = Guid.NewGuid(),
            Name = "Inactive Flood",
            Description = "An inactive flood crisis event.",
            Type = CrisisType.Flood,
            IsActive = false,
            StartedAt = DateTime.UtcNow
        });
    }

    [Theory]
    [InlineData(UserRole.Admin)]
    [InlineData(UserRole.Coordinator)]
    public async Task GetAllAsync_AdminAndCoordinator_CanViewAllCrises(
        UserRole role)
    {
        var user = AddUser(role);
        AddInactiveCrisis();

        _crises.Crises.Add(new CrisisEvent
        {
            Id = Guid.NewGuid(),
            Name = "Active Flood",
            Description = "An active flood crisis event.",
            Type = CrisisType.Flood,
            IsActive = true,
            StartedAt = DateTime.UtcNow
        });

        var result = await CreateService().GetAllAsync(user.Id);

        Assert.Equal(2, result.Count);
    }

    [Theory]
    [InlineData(UserRole.Citizen)]
    [InlineData(UserRole.Volunteer)]
    public async Task GetAllAsync_CitizenAndVolunteer_CanOnlyViewActiveCrises(
        UserRole role)
    {
        var user = AddUser(role);
        AddInactiveCrisis();

        _crises.Crises.Add(new CrisisEvent
        {
            Id = Guid.NewGuid(),
            Name = "Active Flood",
            Description = "An active flood crisis event.",
            Type = CrisisType.Flood,
            IsActive = true,
            StartedAt = DateTime.UtcNow
        });

        var result = await CreateService().GetAllAsync(user.Id);

        Assert.Single(result);
        Assert.True(result[0].IsActive);
    }

    [Theory]
    [InlineData(UserRole.Admin, true)]
    [InlineData(UserRole.Coordinator, true)]
    [InlineData(UserRole.Citizen, false)]
    [InlineData(UserRole.Volunteer, false)]
    public async Task GetByIdAsync_RespectsInactiveCrisisVisibility(
        UserRole role,
        bool shouldSeeInactive)
    {
        var user = AddUser(role);
        AddInactiveCrisis();

        var crisisId = _crises.Crises[0].Id;

        var result = await CreateService().GetByIdAsync(
            crisisId,
            user.Id);

        if (shouldSeeInactive)
        {
            Assert.NotNull(result);
            Assert.False(result.IsActive);
        }
        else
        {
            Assert.Null(result);
        }
    }

    [Fact]
    public async Task GetAllAsync_InactiveUser_ThrowsUnauthorizedAccessException()
    {
        var user = AddUser(UserRole.Citizen, isActive: false);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => CreateService().GetAllAsync(user.Id));
    }

    [Fact]
    public async Task GetAllAsync_UnsupportedRole_ThrowsUnauthorizedAccessException()
    {
        var user = AddUser((UserRole)999);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => CreateService().GetAllAsync(user.Id));
    }

    [Fact]
    public async Task GetAllAsync_UnknownUser_ThrowsUnauthorizedAccessException()
    {
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => CreateService().GetAllAsync(Guid.NewGuid()));
    }

    private sealed class FakeCrisisEventRepository : ICrisisEventRepository
    {
        public List<CrisisEvent> Crises { get; } = new();

        public Task AddAsync(CrisisEvent crisisEvent)
        {
            Crises.Add(crisisEvent);
            return Task.CompletedTask;
        }

        public Task<CrisisEvent?> GetByIdAsync(Guid id)
        {
            return Task.FromResult(
                Crises.FirstOrDefault(c => c.Id == id));
        }

        public Task<List<CrisisEvent>> GetAllAsync(bool activeOnly)
        {
            var result = activeOnly
                ? Crises.Where(c => c.IsActive).ToList()
                : Crises.ToList();

            return Task.FromResult(result);
        }

        public Task UpdateAsync(CrisisEvent crisisEvent)
        {
            return Task.CompletedTask;
        }
    }

    private sealed class FakeUserRepository : IUserRepository
    {
        public List<User> Users { get; } = new();

        public Task<User?> GetByIdAsync(Guid id)
        {
            return Task.FromResult(
                Users.FirstOrDefault(u => u.Id == id));
        }

        public Task<User?> GetByEmailAsync(string email)
        {
            return Task.FromResult(
                Users.FirstOrDefault(u => u.Email == email));
        }

        public Task AddAsync(User user)
        {
            Users.Add(user);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(User user)
        {
            return Task.CompletedTask;
        }

        public Task<User?> ChangeRoleSafelyAsync(
            Guid targetUserId,
            UserRole newRole)
        {
            var user = Users.FirstOrDefault(u => u.Id == targetUserId);

            if (user is not null)
                user.Role = newRole;

            return Task.FromResult(user);
        }
    }

    private sealed class FakeAuditRepository : IAuditRepository
    {
        public Task AddAsync(AuditEvent auditEvent)
        {
            return Task.CompletedTask;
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

    private sealed class FakeUnitOfWork : IUnitOfWork
    {
        public Task<T> ExecuteInTransactionAsync<T>(
            Func<Task<T>> operation)
        {
            return operation();
        }
    }
}
