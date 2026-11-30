
using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Persistence;
using Infrastructure.Repositories;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Domain.Tests;

public class AiRecommendationConcurrencyTests
{
    private static readonly Guid TestUserId =
        Guid.Parse("11111111-1111-1111-1111-111111111111");

    private static readonly Guid TestCrisisId =
        Guid.Parse("22222222-2222-2222-2222-222222222222");

    [SqlServerFact]
    public async Task ConcurrentReviews_OnlyFirstDecisionCanBeSaved()
    {
        var baseConnectionString =
            Environment.GetEnvironmentVariable(
                "HUMANITARIAN_TEST_CONNECTION");

        if (string.IsNullOrWhiteSpace(baseConnectionString))
        {
            throw new InvalidOperationException(
                "Set the HUMANITARIAN_TEST_CONNECTION environment variable first.");
        }

        // Give this test its own database so it cannot interfere
        // with other SQL Server concurrency tests.
        var connectionBuilder =
            new SqlConnectionStringBuilder(baseConnectionString)
            {
                InitialCatalog =
                    $"HumanitarianPlatform_AiConcurrency_{Guid.NewGuid():N}"
            };

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer(connectionBuilder.ConnectionString)
            .Options;

        var requestId = Guid.NewGuid();
        var recommendationId = Guid.NewGuid();

        var reviewer1Id = Guid.NewGuid();
        var reviewer2Id = Guid.NewGuid();

        try
        {
            // Arrange: create the database and pending recommendation.
            await using (var setupContext = new AppDbContext(options))
            {
                await setupContext.Database.MigrateAsync();

                var request = new AssistanceRequest
                {
                    Id = requestId,
                    Title = "AI concurrency test request",
                    Description = "Testing simultaneous human reviews",
                    AidNeeded = ResourceCategory.Food,
                    PeopleAffected = 10,
                    Latitude = 6.9271,
                    Longitude = 79.8612,
                    RequestedByUserId = TestUserId,
                    CrisisEventId = TestCrisisId,
                    CreatedAt = DateTime.UtcNow
                };

                setupContext.AssistanceRequests.Add(request);

                setupContext.AiRecommendations.Add(
                    new AiRecommendation
                    {
                        Id = recommendationId,
                        AssistanceRequestId = requestId,
                        SuggestedUrgency = UrgencyLevel.High,
                        Confidence = 0.90,
                        Rationale = "Concurrency test recommendation",
                        CreatedAt = DateTime.UtcNow
                    });

                await setupContext.SaveChangesAsync();
            }

            bool firstDecisionSucceeded;
            bool secondDecisionSucceeded;

            // Both coordinators load the same pending recommendation
            // before either one attempts to save a decision.
            await using (var firstContext = new AppDbContext(options))
            await using (var secondContext = new AppDbContext(options))
            {
                var firstRepository =
                    new AiRecommendationRepository(firstContext);

                var secondRepository =
                    new AiRecommendationRepository(secondContext);

                var firstCopy =
                    await firstRepository.GetLatestForRequestAsync(requestId);

                var secondCopy =
                    await secondRepository.GetLatestForRequestAsync(requestId);

                Assert.NotNull(firstCopy);
                Assert.NotNull(secondCopy);

                Assert.Equal(HumanDecision.Pending, firstCopy.Decision);
                Assert.Equal(HumanDecision.Pending, secondCopy.Decision);

                // Coordinator 1 approves.
                firstCopy.Review(
                    HumanDecision.Approved,
                    reviewer1Id,
                    null,
                    null);

                // Coordinator 2 independently rejects the stale copy.
                secondCopy.Review(
                    HumanDecision.Rejected,
                    reviewer2Id,
                    null,
                    "Second coordinator decision");

                // First database update should succeed.
                firstDecisionSucceeded =
                    await firstRepository.TryUpdatePendingReviewAsync(
                        firstCopy);

                // Second update must fail because the database
                // no longer contains a Pending recommendation.
                secondDecisionSucceeded =
                    await secondRepository.TryUpdatePendingReviewAsync(
                        secondCopy);
            }

            // Assert: exactly one decision succeeded.
            Assert.True(firstDecisionSucceeded);
            Assert.False(secondDecisionSucceeded);

            // Verify the actual persisted database values.
            await using (var verificationContext = new AppDbContext(options))
            {
                var persisted = await verificationContext.AiRecommendations
                    .AsNoTracking()
                    .SingleAsync(r => r.Id == recommendationId);

                Assert.Equal(HumanDecision.Approved, persisted.Decision);
                Assert.Equal(reviewer1Id, persisted.ReviewedByUserId);
                Assert.Equal(UrgencyLevel.High, persisted.FinalUrgency);
                Assert.NotNull(persisted.ReviewedAt);
            }
        }
        finally
        {
            // Clean up this test's isolated database.
            await using var cleanupContext = new AppDbContext(options);
            await cleanupContext.Database.EnsureDeletedAsync();
        }
    }
}
