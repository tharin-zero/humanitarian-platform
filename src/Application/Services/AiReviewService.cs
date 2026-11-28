
using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;

namespace Application.Services;

public class AiReviewService
{
    private readonly IAssistanceRequestRepository _requests;
    private readonly IAiRecommendationRepository _recommendations;
    private readonly IUrgencyClassifier _classifier;
    private readonly IAuditRepository _audit;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUserRepository _users;

    public AiReviewService(
        IAssistanceRequestRepository requests,
        IAiRecommendationRepository recommendations,
        IUrgencyClassifier classifier,
        IAuditRepository audit,
        IUnitOfWork unitOfWork,
        IUserRepository users)
    {
        _requests = requests;
        _recommendations = recommendations;
        _classifier = classifier;
        _audit = audit;
        _unitOfWork = unitOfWork;
        _users = users;
    }

    private async Task EnsureAuthorizedStaffAsync(Guid userId)
    {
        var user = await _users.GetByIdAsync(userId);

        if (user is null ||
            !user.IsActive ||
            (user.Role != UserRole.Coordinator &&
             user.Role != UserRole.Admin))
        {
            throw new UnauthorizedAccessException(
                "Only active Coordinators and Administrators can access AI reviews.");
        }
    }

    public async Task<AiRecommendation?> RequestReviewAsync(
        Guid requestId,
        Guid actorId)
    {
        await EnsureAuthorizedStaffAsync(actorId);

        return await _unitOfWork.ExecuteInTransactionAsync<AiRecommendation?>(async () =>
        {
            var request = await _requests.GetByIdAsync(requestId);

            if (request is null)
                return null;

            if (request.Status is not (RequestStatus.Submitted or RequestStatus.UnderReview))
                throw new InvalidOperationException(
                    $"A review can't be requested while the request is {request.Status}.");

            var latest = await _recommendations.GetLatestForRequestAsync(requestId);

            if (latest is not null && latest.Decision == HumanDecision.Pending)
                throw new InvalidOperationException(
                    "A recommendation for this request is already waiting for review.");

            var suggestion = await _classifier.SuggestAsync(request);

            var recommendation = new AiRecommendation
            {
                Id = Guid.NewGuid(),
                AssistanceRequestId = request.Id,
                SuggestedUrgency = suggestion.Urgency,
                Confidence = suggestion.Confidence,
                Rationale = suggestion.Rationale,
                CreatedAt = DateTime.UtcNow
            };

            await _recommendations.AddAsync(recommendation);

            if (request.Status == RequestStatus.Submitted)
            {
                request.ChangeStatus(RequestStatus.UnderReview);
                await _requests.UpdateAsync(request);
            }

            await _audit.AddAsync(new AuditEvent
            {
                Action = "AiRecommendationCreated",
                EntityType = nameof(AiRecommendation),
                EntityId = recommendation.Id,
                PerformedByUserId = actorId,
                Details = $"Suggested {suggestion.Urgency} " +
                          $"(confidence {suggestion.Confidence:0.00}) " +
                          $"for request {request.Id}. {suggestion.Rationale}"
            });

            return recommendation;
        });
    }

    public async Task<AiRecommendation?> GetLatestAsync(
        Guid requestId,
        Guid actorId)
    {
        await EnsureAuthorizedStaffAsync(actorId);

        return await _recommendations.GetLatestForRequestAsync(requestId);
    }

    public async Task<AiRecommendation?> ReviewLatestAsync(
        Guid requestId,
        Guid reviewerId,
        HumanDecision decision,
        UrgencyLevel? finalUrgency,
        string? reason)
    {
        await EnsureAuthorizedStaffAsync(reviewerId);

        return await _unitOfWork.ExecuteInTransactionAsync<AiRecommendation?>(async () =>
        {
            var recommendation =
                await _recommendations.GetLatestForRequestAsync(requestId);

            if (recommendation is null)
                return null;

            var urgencyForReview = decision == HumanDecision.Rejected
                ? null
                : finalUrgency;

            recommendation.Review(
                decision,
                reviewerId,
                urgencyForReview,
                reason);

            var updated = await _recommendations.TryUpdatePendingReviewAsync(
                recommendation);

            if (!updated)
                throw new InvalidOperationException(
                    "This recommendation has already been reviewed by another coordinator.");

            if (recommendation.FinalUrgency is { } newUrgency &&
                (decision == HumanDecision.Approved ||
                 decision == HumanDecision.Overridden))
            {
                var request = await _requests.GetByIdAsync(requestId);

                if (request is not null)
                {
                    request.Urgency = newUrgency;
                    await _requests.UpdateAsync(request);
                }
            }

            await _audit.AddAsync(new AuditEvent
            {
                Action = "AiRecommendationReviewed",
                EntityType = nameof(AiRecommendation),
                EntityId = recommendation.Id,
                PerformedByUserId = reviewerId,
                Details = $"Decision {decision}; " +
                          $"final urgency {recommendation.FinalUrgency?.ToString() ?? "none"}; " +
                          $"reason: {reason ?? "none"}"
            });

            return recommendation;
        });
    }
}
