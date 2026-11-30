using Api.BackgroundJobs;
using Application.DTOs;
using Application.Interfaces;
using Application.Integrations;
using Application.Services;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Persistence;
using Infrastructure.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Domain.Tests;

public class Phase4CompletionTests
{
    private static readonly Guid ActorId = Guid.Parse("AAAAAAAA-0000-0000-0000-000000000001");
    private static readonly Guid CitizenId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly Guid CrisisId = Guid.Parse("22222222-2222-2222-2222-222222222222");

    [Fact]
    public async Task ManualShelterAllocation_WhenQuantityExceedsRemaining_RollsBackAndExplainsRemainingSpaces()
    {
        await using var connection = await OpenAsync();
        var options = Options(connection);
        var requestId = Guid.NewGuid();
        var shelterId = Guid.NewGuid();

        await using (var setup = new AppDbContext(options))
        {
            await setup.Database.EnsureCreatedAsync();
            setup.AssistanceRequests.Add(CreateRequest(requestId, CitizenId, ResourceCategory.Food, 5, RequestStatus.Approved));
            var shelter = new Shelter
            {
                Id = shelterId,
                Name = "Test Shelter North",
                Address = "North school hall",
                Capacity = 50,
                Latitude = -17.8,
                Longitude = 31.05
            };
            shelter.Admit(48);
            setup.Shelters.Add(shelter);
            await setup.SaveChangesAsync();
        }

        await using (var context = new AppDbContext(options))
        {
            var service = CreateAllocationService(context);
            var error = await Assert.ThrowsAsync<InvalidOperationException>(
                () => service.AllocateShelterAsync(requestId, ActorId, shelterId, 5));
            Assert.Equal("Only 2 spaces remain at Test Shelter North (requested 5).", error.Message);
        }

        await using (var verify = new AppDbContext(options))
        {
            var shelter = await verify.Shelters.SingleAsync(x => x.Id == shelterId);
            var allocations = await verify.Allocations.CountAsync(x => x.AssistanceRequestId == requestId);
            Assert.Equal(48, shelter.CurrentOccupancy);
            Assert.Equal(0, allocations);
        }
    }

    [Fact]
    public async Task ManualResourceAllocation_WhenStockIsInsufficient_RollsBackAndExplainsRemainingStock()
    {
        await using var connection = await OpenAsync();
        var options = Options(connection);
        var requestId = Guid.NewGuid();
        var resourceId = Guid.NewGuid();

        await using (var setup = new AppDbContext(options))
        {
            await setup.Database.EnsureCreatedAsync();
            setup.AssistanceRequests.Add(CreateRequest(requestId, CitizenId, ResourceCategory.Food, 5, RequestStatus.Approved));
            var resource = new Resource
            {
                Id = resourceId,
                Name = "Test Food Store",
                Category = ResourceCategory.Food,
                Unit = "packs",
                Latitude = -17.82,
                Longitude = 31.02
            };
            resource.AddStock(3);
            setup.Resources.Add(resource);
            await setup.SaveChangesAsync();
        }

        await using (var context = new AppDbContext(options))
        {
            var service = CreateAllocationService(context);
            var error = await Assert.ThrowsAsync<InvalidOperationException>(
                () => service.AllocateResourceAsync(requestId, ActorId, resourceId, 5));
            Assert.Equal("Only 3 units of Test Food Store remain (requested 5).", error.Message);
        }

        await using (var verify = new AppDbContext(options))
        {
            var resource = await verify.Resources.SingleAsync(x => x.Id == resourceId);
            var allocations = await verify.Allocations.CountAsync(x => x.AssistanceRequestId == requestId);
            var movements = await verify.ResourceMovements.CountAsync(x => x.AssistanceRequestId == requestId);
            Assert.Equal(3, resource.QuantityAvailable);
            Assert.Equal(0, allocations);
            Assert.Equal(0, movements);
        }
    }

    [Fact]
    public async Task ManualResourceAllocation_WhenCategoryDiffers_ShowsActionableValidationMessage()
    {
        await using var connection = await OpenAsync();
        var options = Options(connection);
        var requestId = Guid.NewGuid();
        var resourceId = Guid.NewGuid();

        await using (var setup = new AppDbContext(options))
        {
            await setup.Database.EnsureCreatedAsync();
            setup.AssistanceRequests.Add(CreateRequest(requestId, CitizenId, ResourceCategory.Food, 2, RequestStatus.Approved));
            var resource = new Resource
            {
                Id = resourceId,
                Name = "Test Water Depot",
                Category = ResourceCategory.Water,
                Unit = "bottles",
                Latitude = -17.9,
                Longitude = 31.08
            };
            resource.AddStock(20);
            setup.Resources.Add(resource);
            await setup.SaveChangesAsync();
        }

        await using (var context = new AppDbContext(options))
        {
            var service = CreateAllocationService(context);
            var error = await Assert.ThrowsAsync<InvalidOperationException>(
                () => service.AllocateResourceAsync(requestId, ActorId, resourceId, 2));
            Assert.Equal("Resource Test Water Depot provides Water, but this request needs Food.", error.Message);
        }
    }

    [Fact]
    public async Task StaffRequestPage_FiltersPaginatesAndIncludesRequesterName()
    {
        await using var connection = await OpenAsync();
        var options = Options(connection);
        var citizenA = Guid.Parse("BBBBBBBB-0000-0000-0000-000000000001");
        var citizenB = Guid.Parse("BBBBBBBB-0000-0000-0000-000000000002");
        var newerId = Guid.NewGuid();
        var olderId = Guid.NewGuid();
        var otherId = Guid.NewGuid();

        await using (var setup = new AppDbContext(options))
        {
            await setup.Database.EnsureCreatedAsync();
            setup.Users.Add(CreateUser(citizenA, "Citizen A", UserRole.Citizen));
            setup.Users.Add(CreateUser(citizenB, "Citizen B", UserRole.Citizen));
            setup.AssistanceRequests.Add(CreateRequest(newerId, citizenA, ResourceCategory.Food, 3, RequestStatus.Submitted, UrgencyLevel.High, new DateTime(2026, 1, 3, 0, 0, 0, DateTimeKind.Utc)));
            setup.AssistanceRequests.Add(CreateRequest(olderId, citizenB, ResourceCategory.Food, 2, RequestStatus.Submitted, UrgencyLevel.High, new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)));
            var underReview = CreateRequest(otherId, citizenA, ResourceCategory.Water, 8, RequestStatus.UnderReview, UrgencyLevel.Critical, new DateTime(2026, 1, 2, 0, 0, 0, DateTimeKind.Utc));
            setup.AssistanceRequests.Add(underReview);
            await setup.SaveChangesAsync();
        }

        await using (var context = new AppDbContext(options))
        {
            var service = new AssistanceRequestService(
                new AssistanceRequestRepository(context), null!, new UnitOfWork(context), new StubUserRepository());

            var first = await service.GetStaffPageAsync(RequestStatus.Submitted, UrgencyLevel.High, null, ResourceCategory.Food, 1, 1);
            Assert.Equal(2, first.TotalCount);
            Assert.Equal(2, first.TotalPages);
            Assert.Single(first.Items);
            Assert.Equal(newerId, first.Items[0].Id);
            Assert.Equal("Citizen A", first.Items[0].RequestedByName);

            var second = await service.GetStaffPageAsync(RequestStatus.Submitted, UrgencyLevel.High, null, ResourceCategory.Food, 2, 1);
            Assert.Equal(olderId, second.Items[0].Id);
            Assert.Equal("Citizen B", second.Items[0].RequestedByName);

            await Assert.ThrowsAsync<ArgumentException>(
                () => service.GetStaffPageAsync(null, null, null, null, 0, 25));
        }
    }

    [Fact]
    public async Task AuditService_ForwardsDateFiltersAndEnrichesActorLabels()
    {
        var from = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var to = new DateTime(2026, 2, 1, 0, 0, 0, DateTimeKind.Utc);
        var actorId = Guid.NewGuid();
        var repository = new CapturingAuditRepository(actorId);
        var service = new AuditService(repository);

        var page = await service.GetPageAsync(1, 25, "ShelterAllocated", "Allocation", null, from, to);

        Assert.Equal(from, repository.FromUtc);
        Assert.Equal(to, repository.ToUtc);
        Assert.Equal("ShelterAllocated", repository.Action);
        Assert.Single(page.Items);
        Assert.Equal("Test Coordinator", page.Items[0].PerformedByName);
        Assert.Equal("Coordinator", page.Items[0].PerformedByRole);
    }

    [Fact]
    public async Task OutboxWorker_WhenRequestStatusPreferenceIsOff_SuppressesAllDelivery()
    {
        await using var connection = await OpenAsync();
        var options = Options(connection);
        var userId = Guid.NewGuid();
        var itemId = Guid.NewGuid();

        await using (var db = new AppDbContext(options))
        {
            await db.Database.EnsureCreatedAsync();
            var user = CreateUser(userId, "Opted Out Citizen", UserRole.Citizen);
            user.EmailNotificationsEnabled = true;
            user.SmsNotificationsEnabled = true;
            user.RequestStatusNotificationsEnabled = false;
            user.PhoneNumber = "+94771234567";
            db.Users.Add(user);
            db.OutboxMessages.Add(new OutboxMessage
            {
                Id = itemId,
                EventType = "NotificationRequested",
                Payload = "{}",
                Status = "Processing",
                DeduplicationKey = $"request:{Guid.NewGuid()}:status:Approved"
            });
            await db.SaveChangesAsync();

            var notifications = new CountingNotificationRepository();
            var email = new CountingEmailSender();
            var sms = new CountingSmsSender();
            var audit = new CountingAuditRepository();
            var item = await db.OutboxMessages.SingleAsync(x => x.Id == itemId);
            var job = new NotificationJob(userId, "Request approved", "Your request was approved.", "dedup-key", "RequestStatus");

            await OutboxWorker.DeliverAsync(db, notifications, email, sms, audit, item, job, CancellationToken.None);

            Assert.Equal(0, notifications.AddCount);
            Assert.Equal(0, email.SendCount);
            Assert.Equal(0, sms.SendCount);
            Assert.Single(audit.Events);
            Assert.Equal("NotificationSuppressed", audit.Events[0].Action);
            Assert.Equal("Processed", item.Status);
            Assert.Equal("Skipped: user preference", item.LastError);
            Assert.NotNull(item.ProcessedAt);
        }
    }

    [Fact]
    public async Task DonationService_ExposesCampaignTotalsAndProgress()
    {
        var campaignId = Guid.NewGuid();
        var campaign = new DonationCampaign
        {
            Id = campaignId,
            Name = "Flood Appeal",
            Description = "Demo campaign",
            Currency = "LKR",
            MonetaryTarget = 1000m,
            Status = DonationCampaignStatus.Active,
            StartsAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
        };
        var totals = new Dictionary<Guid, CampaignTotals>
        {
            [campaignId] = new CampaignTotals(250m, 100m, 50m, 3)
        };
        var service = new DonationService(new CampaignTotalsRepository(campaign, totals), null!, null!, null!);

        var campaigns = await service.GetCampaignsAsync();

        var result = Assert.Single(campaigns);
        Assert.Equal(250m, result.ReceivedMonetaryTotal);
        Assert.Equal(100m, result.PledgedMonetaryTotal);
        Assert.Equal(50m, result.AllocatedMonetaryTotal);
        Assert.Equal(3, result.DonationCount);
        Assert.Equal(25d, result.ProgressPercent!.Value);
    }

    private static async Task<SqliteConnection> OpenAsync()
    {
        var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        return connection;
    }

    private static DbContextOptions<AppDbContext> Options(SqliteConnection connection) =>
        new DbContextOptionsBuilder<AppDbContext>().UseSqlite(connection).Options;

    private static CrisisEvent CreateCrisis() => new()
    {
        Id = CrisisId,
        Name = "Southern Province Floods",
        Description = "Demo crisis",
        Type = CrisisType.Flood,
        IsActive = true,
        StartedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
    };

    private static User CreateUser(Guid id, string name, UserRole role) => new()
    {
        Id = id,
        FullName = name,
        Email = $"{id:N}@test.local",
        PasswordHash = "test-hash",
        Role = role,
        IsActive = true,
        CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
    };

    private static AssistanceRequest CreateRequest(
        Guid id,
        Guid userId,
        ResourceCategory aid,
        int people,
        RequestStatus status,
        UrgencyLevel urgency = UrgencyLevel.Medium,
        DateTime? createdAt = null)
    {
        var request = new AssistanceRequest
        {
            Id = id,
            Title = "Demo request",
            Description = "Demo request description",
            AidNeeded = aid,
            PeopleAffected = people,
            Urgency = urgency,
            Latitude = -17.8,
            Longitude = 31.05,
            RequestedByUserId = userId,
            CrisisEventId = CrisisId,
            CreatedAt = createdAt ?? new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
        };
        while (request.Status != status)
        {
            request.ChangeStatus(status switch
            {
                RequestStatus.UnderReview => RequestStatus.UnderReview,
                RequestStatus.Approved when request.Status == RequestStatus.Submitted => RequestStatus.UnderReview,
                RequestStatus.Approved => RequestStatus.Approved,
                RequestStatus.InProgress when request.Status == RequestStatus.Approved => RequestStatus.InProgress,
                RequestStatus.Completed when request.Status == RequestStatus.InProgress => RequestStatus.Completed,
                _ => throw new InvalidOperationException("Unsupported test status.")
            });
        }
        return request;
    }

    private static AllocationService CreateAllocationService(AppDbContext context) => new(
        new AssistanceRequestRepository(context),
        new ShelterRepository(context),
        new ResourceRepository(context),
        new AllocationRepository(context),
        new AuditRepository(context),
        new NoPickStrategy(),
        new UnitOfWork(context),
        new StubUserRepository(ActorId, UserRole.Coordinator));

    private sealed class NoPickStrategy : IAllocationStrategy
    {
        public Shelter? PickShelter(AssistanceRequest request, IReadOnlyList<Shelter> candidates) => null;
        public Resource? PickResource(AssistanceRequest request, IReadOnlyList<Resource> candidates) => null;
    }

    private sealed class StubUserRepository : IUserRepository
    {
        private readonly Guid _userId;
        private readonly UserRole _role;

        public StubUserRepository(Guid userId = default, UserRole role = UserRole.Coordinator)
        {
            _userId = userId == Guid.Empty ? ActorId : userId;
            _role = role;
        }

        public Task<User?> GetByIdAsync(Guid id) => Task.FromResult<User?>(
            CreateUser(id == Guid.Empty ? _userId : id, "Test Coordinator", _role));

        public Task<User?> GetByEmailAsync(string email) => Task.FromResult<User?>(null);
        public Task AddAsync(User user) => Task.CompletedTask;
        public Task UpdateAsync(User user) => Task.CompletedTask;
        public Task<User?> ChangeRoleSafelyAsync(Guid targetUserId, UserRole newRole) => Task.FromResult<User?>(null);
    }

    private sealed class CapturingAuditRepository : IAuditRepository
    {
        private readonly Guid _actorId;

        public CapturingAuditRepository(Guid actorId) => _actorId = actorId;

        public string? Action { get; private set; }
        public DateTime? FromUtc { get; private set; }
        public DateTime? ToUtc { get; private set; }

        public Task AddAsync(AuditEvent auditEvent) => Task.CompletedTask;

        public Task<(List<AuditEvent> Items, int TotalCount)> GetPageAsync(
            int page,
            int pageSize,
            string? action,
            string? entityType,
            Guid? performedByUserId) =>
            GetPageAsync(page, pageSize, action, entityType, performedByUserId, null, null);

        public Task<(List<AuditEvent> Items, int TotalCount)> GetPageAsync(
            int page,
            int pageSize,
            string? action,
            string? entityType,
            Guid? performedByUserId,
            DateTime? fromUtc,
            DateTime? toUtc)
        {
            Action = action;
            FromUtc = fromUtc;
            ToUtc = toUtc;
            var item = new AuditEvent
            {
                Id = Guid.NewGuid(),
                Action = action ?? "Audit",
                EntityType = entityType ?? "Allocation",
                EntityId = Guid.NewGuid(),
                PerformedByUserId = _actorId,
                Details = "Details",
                OccurredAt = DateTime.UtcNow
            };
            return Task.FromResult<(List<AuditEvent>, int)>((new List<AuditEvent> { item }, 1));
        }

        public Task<Dictionary<Guid, (string Name, string? Role)>> GetActorLabelsAsync(IEnumerable<Guid> userIds) =>
            Task.FromResult(userIds.Distinct().ToDictionary(id => id, _ => ("Test Coordinator", (string?)"Coordinator")));
    }

    private sealed class CountingNotificationRepository : INotificationRepository
    {
        public int AddCount { get; private set; }
        public Task AddIfNotExistsAsync(Notification notification) { AddCount++; return Task.CompletedTask; }
        public Task<List<Notification>> GetByUserIdAsync(Guid userId) => Task.FromResult(new List<Notification>());
    }

    private sealed class CountingEmailSender : IEmailSender
    {
        public int SendCount { get; private set; }
        public Task SendAsync(EmailMessage message, CancellationToken cancellationToken = default) { SendCount++; return Task.CompletedTask; }
    }

    private sealed class CountingSmsSender : ISmsSender
    {
        public int SendCount { get; private set; }
        public Task SendAsync(SmsMessage message, CancellationToken cancellationToken = default) { SendCount++; return Task.CompletedTask; }
    }

    private sealed class CountingAuditRepository : IAuditRepository
    {
        public List<AuditEvent> Events { get; } = new();
        public Task AddAsync(AuditEvent auditEvent) { Events.Add(auditEvent); return Task.CompletedTask; }
        public Task<(List<AuditEvent> Items, int TotalCount)> GetPageAsync(int page, int pageSize, string? action, string? entityType, Guid? performedByUserId) =>
            Task.FromResult<(List<AuditEvent>, int)>((new List<AuditEvent>(), 0));
    }

    private sealed class CampaignTotalsRepository : IDonationRepository
    {
        private readonly DonationCampaign _campaign;
        private readonly Dictionary<Guid, CampaignTotals> _totals;

        public CampaignTotalsRepository(DonationCampaign campaign, Dictionary<Guid, CampaignTotals> totals)
        {
            _campaign = campaign;
            _totals = totals;
        }

        public Task<Dictionary<Guid, CampaignTotals>> GetCampaignTotalsAsync() => Task.FromResult(_totals);
        public Task<List<DonationCampaign>> GetCampaignsAsync() => Task.FromResult(new List<DonationCampaign> { _campaign });
        public Task<Donor?> GetDonorAsync(Guid id) => throw new NotSupportedException();
        public Task<Donor?> GetDonorByUserAsync(Guid userId) => throw new NotSupportedException();
        public Task AddDonorAsync(Donor donor) => throw new NotSupportedException();
        public Task<List<Donor>> GetDonorsAsync() => throw new NotSupportedException();
        public Task<DonationCampaign?> GetCampaignAsync(Guid id) => throw new NotSupportedException();
        public Task AddCampaignAsync(DonationCampaign campaign) => throw new NotSupportedException();
        public Task SaveCampaignAsync(DonationCampaign campaign) => throw new NotSupportedException();
        public Task<Donation?> GetDonationAsync(Guid id) => throw new NotSupportedException();
        public Task<List<Donation>> GetDonationsAsync(Guid? donorId, Guid? campaignId, DonationStatus? status) => throw new NotSupportedException();
        public Task AddDonationAsync(Donation donation) => throw new NotSupportedException();
        public Task SaveDonationAsync(Donation donation) => throw new NotSupportedException();
        public Task AddAllocationAsync(DonationAllocation allocation) => throw new NotSupportedException();
        public Task<List<DonationAllocation>> GetAllocationsAsync(Guid donationId) => throw new NotSupportedException();
        public Task<bool> CrisisExistsAsync(Guid id) => throw new NotSupportedException();
        public Task<bool> ShelterExistsAsync(Guid id) => throw new NotSupportedException();
    }
}
