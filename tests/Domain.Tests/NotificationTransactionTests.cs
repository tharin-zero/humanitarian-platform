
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

public class NotificationTransactionTests
{
    [Fact]
    public async Task ChangeStatusAsync_WhenNotificationFails_RollsBackStatusChange()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        var requestId = Guid.NewGuid();
        var coordinatorId = Guid.NewGuid();

        await using (var setupContext = new AppDbContext(options))
        {
            await setupContext.Database.EnsureCreatedAsync();

            var request = new AssistanceRequest
            {
                Id = requestId,
                Title = "Test flood assistance request",
                Description = "Integration test request",
                AidNeeded = ResourceCategory.Food,
                PeopleAffected = 10,
                Latitude = 6.9271,
                Longitude = 79.8612,
                RequestedByUserId = Guid.Parse(
                    "11111111-1111-1111-1111-111111111111"),
                CrisisEventId = Guid.Parse(
                    "22222222-2222-2222-2222-222222222222"),
                CreatedAt = DateTime.UtcNow
            };

            setupContext.AssistanceRequests.Add(request);
            await setupContext.SaveChangesAsync();
        }

        await using (var context = new AppDbContext(options))
        {
            var requestRepository =
                new AssistanceRequestRepository(context);

            var failingNotificationRepository =
                new FailingNotificationRepository();

            var notificationService =
                new NotificationService(
                    failingNotificationRepository,
                    new FailingOutboxPublisher());

            var unitOfWork = new UnitOfWork(context);

            var service = new AssistanceRequestService(
                requestRepository,
                notificationService,
                unitOfWork,
                new TestUserRepository(coordinatorId));

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => service.ChangeStatusAsync(
                    requestId,
                    RequestStatus.UnderReview,
                    coordinatorId));
        }

        await using (var verificationContext = new AppDbContext(options))
        {
            var persistedRequest =
                await verificationContext.AssistanceRequests
                    .AsNoTracking()
                    .SingleAsync(r => r.Id == requestId);

            Assert.Equal(
                RequestStatus.Submitted,
                persistedRequest.Status);
        }
    }

    private sealed class TestUserRepository : IUserRepository
    {
        private readonly Guid _coordinatorId;

        public TestUserRepository(Guid coordinatorId)
        {
            _coordinatorId = coordinatorId;
        }

        public Task<User?> GetByIdAsync(Guid id)
        {
            if (id != _coordinatorId)
                return Task.FromResult<User?>(null);

            return Task.FromResult<User?>(new User
            {
                Id = _coordinatorId,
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

    private sealed class FailingNotificationRepository
        : INotificationRepository
    {
        public Task AddIfNotExistsAsync(Notification notification)
        {
            throw new InvalidOperationException(
                "Simulated notification persistence failure.");
        }

        public Task<List<Notification>> GetByUserIdAsync(Guid userId)
        {
            return Task.FromResult(new List<Notification>());
        }
    }

    private sealed class FailingOutboxPublisher : IOutboxPublisher
    {
        public Task PublishAsync<T>(
            string eventType,
            T payload,
            CancellationToken cancellationToken = default)
        {
            throw new InvalidOperationException(
                "Simulated outbox publishing failure.");
        }
    }
}
