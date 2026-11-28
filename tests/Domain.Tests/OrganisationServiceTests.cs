using Application.DTOs;
using Application.Interfaces;
using Application.Services;
using Domain.Entities;
using Domain.Enums;
using Xunit;

namespace Domain.Tests;

public class OrganisationServiceTests
{
    private readonly FakeOrganisationRepository _organisations = new();
    private readonly FakeUserRepository _users = new();
    private readonly FakeAuditRepository _audit = new();
    private readonly FakeUnitOfWork _unitOfWork = new();

    private OrganisationService CreateService() =>
        new(_organisations, _users, _audit, _unitOfWork);

    private User AddUser(UserRole role = UserRole.Citizen, bool active = true)
    {
        var user = new User
        {
            Id = Guid.NewGuid(),
            FullName = "Test User",
            Email = $"{Guid.NewGuid()}@test.local",
            Role = role,
            IsActive = active
        };
        _users.Items.Add(user);
        return user;
    }

    private static CreateOrganisationDto ValidCreateDto() =>
        new(
            "Relief Partners",
            "A humanitarian organisation providing emergency relief.",
            OrganisationType.Ngo,
            "REG-1001",
            "contact@relief.test",
            "+94112223333",
            "Colombo, Sri Lanka");

    [Fact]
    public async Task RegisterAsync_CreatesPendingOrganisation_AndAuditsIt()
    {
        var user = AddUser();

        var result = await CreateService().RegisterAsync(ValidCreateDto(), user.Id);

        Assert.Equal(OrganisationStatus.Pending, result.Status);
        Assert.Equal(user.Id, result.CreatedByUserId);
        Assert.Single(_organisations.Items);
        Assert.Single(_audit.Events);
        Assert.Equal("OrganisationRegistered", _audit.Events[0].Action);
    }

    [Fact]
    public async Task RegisterAsync_RejectsDuplicateRegistrationNumber()
    {
        var user = AddUser();
        _organisations.Items.Add(new Organisation
        {
            Id = Guid.NewGuid(),
            RegistrationNumber = "REG-1001"
        });

        await Assert.ThrowsAsync<ArgumentException>(
            () => CreateService().RegisterAsync(ValidCreateDto(), user.Id));
    }

    [Fact]
    public async Task GetDirectoryAsync_ReturnsOnlyVerifiedOrganisations()
    {
        var user = AddUser();
        _organisations.Items.Add(new Organisation { Id = Guid.NewGuid(), Name = "Verified", Status = OrganisationStatus.Verified });
        _organisations.Items.Add(new Organisation { Id = Guid.NewGuid(), Name = "Pending", Status = OrganisationStatus.Pending });
        _organisations.Items.Add(new Organisation { Id = Guid.NewGuid(), Name = "Suspended", Status = OrganisationStatus.Suspended });

        var result = await CreateService().GetDirectoryAsync(user.Id);

        var item = Assert.Single(result);
        Assert.Equal("Verified", item.Name);
    }

    [Fact]
    public async Task SetStatusAsync_OnlyAdministratorCanVerifyOrganisation()
    {
        var citizen = AddUser();
        var organisation = new Organisation { Id = Guid.NewGuid(), CreatedByUserId = citizen.Id };

        _organisations.Items.Add(organisation);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => CreateService().SetStatusAsync(organisation.Id, OrganisationStatus.Verified, citizen.Id));
    }

    [Fact]
    public async Task SetStatusAsync_AdminCanVerifyOrganisation_AndAuditIt()
    {
        var admin = AddUser(UserRole.Admin);
        var organisation = new Organisation { Id = Guid.NewGuid(), Status = OrganisationStatus.Pending };
        _organisations.Items.Add(organisation);

        var result = await CreateService().SetStatusAsync(
            organisation.Id, OrganisationStatus.Verified, admin.Id);

        Assert.NotNull(result);
        Assert.Equal(OrganisationStatus.Verified, result.Status);
        Assert.Single(_audit.Events);
        Assert.Equal("OrganisationStatusChanged", _audit.Events[0].Action);
    }

    [Fact]
    public async Task UpdateAsync_NonOwnerCannotUpdateOrganisation()
    {
        var owner = AddUser();
        var otherUser = AddUser();
        var organisation = new Organisation
        {
            Id = Guid.NewGuid(),
            CreatedByUserId = owner.Id,
            Status = OrganisationStatus.Pending
        };
        _organisations.Items.Add(organisation);

        var dto = new UpdateOrganisationDto(
            "Updated Relief",
            "An updated humanitarian organisation description.",
            OrganisationType.Ngo,
            null,
            "updated@relief.test",
            null,
            "Kandy, Sri Lanka");

        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => CreateService().UpdateAsync(organisation.Id, dto, otherUser.Id));
    }

    private sealed class FakeOrganisationRepository : IOrganisationRepository
    {
        public List<Organisation> Items { get; } = new();

        public Task AddAsync(Organisation organisation)
        {
            Items.Add(organisation);
            return Task.CompletedTask;
        }

        public Task<Organisation?> GetByIdAsync(Guid id) =>
            Task.FromResult(Items.FirstOrDefault(x => x.Id == id));

        public Task<List<Organisation>> GetAllAsync(bool verifiedAndActiveOnly)
        {
            var result = verifiedAndActiveOnly
                ? Items.Where(x => x.Status == OrganisationStatus.Verified).ToList()
                : Items.ToList();
            return Task.FromResult(result);
        }

        public Task UpdateAsync(Organisation organisation) => Task.CompletedTask;

        public Task<bool> RegistrationNumberExistsAsync(string registrationNumber, Guid? excludingId = null) =>
            Task.FromResult(Items.Any(x =>
                x.RegistrationNumber == registrationNumber &&
                (!excludingId.HasValue || x.Id != excludingId.Value)));
    }

    private sealed class FakeUserRepository : IUserRepository
    {
        public List<User> Items { get; } = new();
        public Task<User?> GetByIdAsync(Guid id) => Task.FromResult(Items.FirstOrDefault(x => x.Id == id));
        public Task<User?> GetByEmailAsync(string email) => Task.FromResult(Items.FirstOrDefault(x => x.Email == email));
        public Task AddAsync(User user) { Items.Add(user); return Task.CompletedTask; }
        public Task UpdateAsync(User user) => Task.CompletedTask;
        public Task<User?> ChangeRoleSafelyAsync(Guid targetUserId, UserRole newRole) =>
            Task.FromResult(Items.FirstOrDefault(x => x.Id == targetUserId));
    }

    private sealed class FakeAuditRepository : IAuditRepository
    {
        public List<AuditEvent> Events { get; } = new();
        public Task AddAsync(AuditEvent auditEvent) { Events.Add(auditEvent); return Task.CompletedTask; }
        public Task<(List<AuditEvent> Items, int TotalCount)> GetPageAsync(
            int page, int pageSize, string? action, string? entityType, Guid? performedByUserId) =>
            Task.FromResult((new List<AuditEvent>(), 0));
    }

    private sealed class FakeUnitOfWork : IUnitOfWork
    {
        public Task<T> ExecuteInTransactionAsync<T>(Func<Task<T>> operation) => operation();
    }
}
