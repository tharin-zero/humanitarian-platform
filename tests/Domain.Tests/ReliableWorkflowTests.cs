using Application.DTOs;
using Application.Interfaces;
using Application.Services;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Outbox;
using Infrastructure.Persistence;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Domain.Tests;

public class ReliableWorkflowTests
{
    private static DbContextOptions<AppDbContext> CreateOptions(string name) =>
        new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite($"Data Source={name};Mode=Memory;Cache=Shared")
            .Options;

    [Fact]
    public void RetryBackoff_IsExponentialAndCapped()
    {
        Assert.Equal(TimeSpan.FromSeconds(5), Api.BackgroundJobs.OutboxWorker.ComputeBackoff(1));
        Assert.Equal(TimeSpan.FromSeconds(10), Api.BackgroundJobs.OutboxWorker.ComputeBackoff(2));
        Assert.Equal(TimeSpan.FromSeconds(20), Api.BackgroundJobs.OutboxWorker.ComputeBackoff(3));
        Assert.Equal(TimeSpan.FromHours(1), Api.BackgroundJobs.OutboxWorker.ComputeBackoff(20));
        Assert.Equal("Pending", Api.BackgroundJobs.OutboxWorker.GetFailureStatus(7));
        Assert.Equal("DeadLetter", Api.BackgroundJobs.OutboxWorker.GetFailureStatus(8));
    }

    [Fact]
    public void FailureRecording_ClearsLeaseAndSchedulesRetryOrDeadLetters()
    {
        var now = DateTime.UtcNow;
        var retry = new OutboxMessage { Attempts = 2, LockedUntil = now.AddMinutes(1) };
        Api.BackgroundJobs.OutboxWorker.RecordFailure(retry, new Exception("temporary"), now);
        Assert.Equal("Pending", retry.Status);
        Assert.Null(retry.LockedUntil);
        Assert.Equal("temporary", retry.LastError);
        Assert.Equal(now.AddSeconds(10), retry.NextAttemptAt);

        var terminal = new OutboxMessage { Attempts = 8, LockedUntil = now.AddMinutes(1) };
        Api.BackgroundJobs.OutboxWorker.RecordFailure(terminal, new Exception("permanent"), now);
        Assert.Equal("DeadLetter", terminal.Status);
        Assert.Equal("permanent", terminal.LastError);
        Assert.Null(terminal.LockedUntil);
    }

    [Fact]
    public async Task ClaimNext_ClaimsOnceAndRecoversExpiredLease()
    {
        var options = CreateOptions(Guid.NewGuid().ToString("N"));
        await using var context = new AppDbContext(options);
        await context.Database.OpenConnectionAsync();
        await context.Database.EnsureCreatedAsync();
        var now = DateTime.UtcNow;
        var message = new OutboxMessage
        {
            Id = Guid.NewGuid(), EventType = "NotificationRequested", Payload = "{}",
            Status = "Pending", OccurredAt = now, NextAttemptAt = now
        };
        context.OutboxMessages.Add(message);
        await context.SaveChangesAsync();

        Assert.Equal(message.Id, await Api.BackgroundJobs.OutboxWorker.ClaimNextAsync(context, now, default));
        Assert.Null(await Api.BackgroundJobs.OutboxWorker.ClaimNextAsync(context, now, default));
        context.ChangeTracker.Clear();
        message = await context.OutboxMessages.SingleAsync();
        message.LockedUntil = now.AddSeconds(-1);
        await context.SaveChangesAsync();

        Assert.Equal(message.Id, await Api.BackgroundJobs.OutboxWorker.ClaimNextAsync(context, now, default));
        context.ChangeTracker.Clear();
        Assert.Equal(2, (await context.OutboxMessages.SingleAsync()).Attempts);
    }

    [Fact]
    public async Task OutboxPublisher_DuplicateNotificationEvent_IsStoredOnlyOnce()
    {
        var options = CreateOptions(Guid.NewGuid().ToString("N"));
        await using var connectionContext = new AppDbContext(options);
        await connectionContext.Database.OpenConnectionAsync();
        await connectionContext.Database.EnsureCreatedAsync();

        var publisher = new OutboxPublisher(connectionContext);
        var userId = Guid.NewGuid();
        var job = new NotificationJob(userId, "Status updated", "Under review", "request:1:under-review");

        await publisher.PublishAsync("NotificationRequested", job);
        await publisher.PublishAsync("NotificationRequested", job);

        Assert.Equal(1, await connectionContext.OutboxMessages.CountAsync());
        Assert.Equal(job.DeduplicationKey,
            (await connectionContext.OutboxMessages.SingleAsync()).DeduplicationKey);
    }

    [Fact]
    public async Task NotificationRepository_DuplicateKey_DoesNotCreateDuplicate()
    {
        var options = CreateOptions(Guid.NewGuid().ToString("N"));
        await using var context = new AppDbContext(options);
        await context.Database.OpenConnectionAsync();
        await context.Database.EnsureCreatedAsync();

        var userId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var repository = new NotificationRepository(context);
        var notification = new Notification
        {
            UserId = userId,
            Title = "Request status",
            Message = "Under review",
            DeduplicationKey = "request:unique:under-review"
        };

        await repository.AddIfNotExistsAsync(notification);
        await repository.AddIfNotExistsAsync(new Notification
        {
            UserId = userId,
            Title = "Request status",
            Message = "Under review",
            DeduplicationKey = "request:unique:under-review"
        });

        Assert.Equal(1, await context.Notifications.CountAsync());
    }

    [Fact]
    public async Task NotificationPreferences_ArePersistedPerUser()
    {
        var options = CreateOptions(Guid.NewGuid().ToString("N"));
        await using var context = new AppDbContext(options);
        await context.Database.OpenConnectionAsync();
        await context.Database.EnsureCreatedAsync();

        var user = await context.Users.SingleAsync(x =>
            x.Id == Guid.Parse("11111111-1111-1111-1111-111111111111"));
        Assert.True(user.EmailNotificationsEnabled);
        Assert.False(user.SmsNotificationsEnabled);

        user.PhoneNumber = "+94771234567";
        user.EmailNotificationsEnabled = false;
        user.SmsNotificationsEnabled = true;
        await context.SaveChangesAsync();

        context.ChangeTracker.Clear();
        var saved = await context.Users.SingleAsync(x => x.Id == user.Id);
        Assert.False(saved.EmailNotificationsEnabled);
        Assert.True(saved.SmsNotificationsEnabled);
        Assert.Equal("+94771234567", saved.PhoneNumber);
    }

    [Fact]
    public async Task RequestStatusChange_PersistsWorkflowEventInSameDatabase()
    {
        var options = CreateOptions(Guid.NewGuid().ToString("N"));
        await using var connectionContext = new AppDbContext(options);
        await connectionContext.Database.OpenConnectionAsync();
        await connectionContext.Database.EnsureCreatedAsync();

        var requesterId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var coordinatorId = Guid.NewGuid();
        var request = new AssistanceRequest
        {
            Id = Guid.NewGuid(),
            Title = "Flood relief",
            Description = "Need clean water",
            AidNeeded = ResourceCategory.Food,
            PeopleAffected = 4,
            Latitude = 6.9,
            Longitude = 79.8,
            RequestedByUserId = requesterId,
            CrisisEventId = Guid.Parse("22222222-2222-2222-2222-222222222222"),
            CreatedAt = DateTime.UtcNow
        };
        connectionContext.AssistanceRequests.Add(request);
        await connectionContext.SaveChangesAsync();

        var users = new StubUserRepository(coordinatorId);
        var service = new AssistanceRequestService(
            new AssistanceRequestRepository(connectionContext),
            new NotificationService(new NotificationRepository(connectionContext),
                new OutboxPublisher(connectionContext)),
            new Infrastructure.Persistence.UnitOfWork(connectionContext),
            users);

        var updated = await service.ChangeStatusAsync(
            request.Id, RequestStatus.UnderReview, coordinatorId);

        Assert.NotNull(updated);
        Assert.Equal(RequestStatus.UnderReview, updated.Status);
        var outbox = await connectionContext.OutboxMessages.SingleAsync();
        Assert.Equal("NotificationRequested", outbox.EventType);
        Assert.Equal("Pending", outbox.Status);
        Assert.Contains(request.Id.ToString(), outbox.Payload);
    }

    private sealed class StubUserRepository : IUserRepository
    {
        private readonly Guid _coordinatorId;
        public StubUserRepository(Guid coordinatorId) => _coordinatorId = coordinatorId;

        public Task<User?> GetByIdAsync(Guid id) => Task.FromResult<User?>(
            id == _coordinatorId
                ? new User { Id = id, Role = UserRole.Coordinator, IsActive = true }
                : id == Guid.Parse("11111111-1111-1111-1111-111111111111")
                    ? new User { Id = id, Role = UserRole.Citizen, IsActive = true }
                    : null);
        public Task<User?> GetByEmailAsync(string email) => Task.FromResult<User?>(null);
        public Task AddAsync(User user) => throw new NotSupportedException();
        public Task UpdateAsync(User user) => throw new NotSupportedException();
        public Task<User?> ChangeRoleSafelyAsync(Guid targetUserId, UserRole newRole) =>
            throw new NotSupportedException();
    }
}
