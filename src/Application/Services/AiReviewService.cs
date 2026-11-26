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

    public AiReviewService(
        IAssistanceRequestRepository requests,
        IAiRecommendationRepository recommendations,
        IUrgencyClassifier classifier,
        IAuditRepository audit)
    {
        _requests = requests;
        _recommendations = recommendations;
        _classifier = classifier;
        _audit = audit;
    }

    // Creates an AI urgency suggestion and moves a Submitted request to UnderReview.
    // Returns null if the request does not exist.
    public async Task<AiRecommendation?> RequestReviewAsync(Guid requestId, Guid actorId)
    {
        var request = await _requests.GetByIdAsync(requestId);
        if (request is null)
            return null;

        if (request.Status is not (RequestStatus.Submitted or RequestStatus.UnderReview))
            throw new InvalidOperationException($"A review can't be requested while the request is {request.Status}.");

        var latest = await _recommendations.GetLatestForRequestAsync(requestId);
        if (latest is not null && latest.Decision == HumanDecision.Pending)
            throw new InvalidOperationException("A recommendation for this request is already waiting for review.");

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
            Details = $"Suggested {suggestion.Urgency} (confidence {suggestion.Confidence:0.00}) for request {request.Id}. {suggestion.Rationale}"
        });

        return recommendation;
    }

    public Task<AiRecommendation?> GetLatestAsync(Guid requestId)
    {
        return _recommendations.GetLatestForRequestAsync(requestId);
    }

    // Records the human decision on the latest recommendation.
    // Returns null if there is no recommendation. Throws InvalidOperationException if it was
    // already reviewed, and ArgumentException if the decision is incomplete.
    public async Task<AiRecommendation?> ReviewLatestAsync(
        Guid requestId, Guid reviewerId, HumanDecision decision, UrgencyLevel? finalUrgency, string? reason)
    {
        var recommendation = await _recommendations.GetLatestForRequestAsync(requestId);
        if (recommendation is null)
            return null;

        // A rejected suggestion never changes the request's urgency
        var urgencyForReview = decision == HumanDecision.Rejected ? null : finalUrgency;

        recommendation.Review(decision, reviewerId, urgencyForReview, reason);
        await _recommendations.UpdateAsync(recommendation);

        if (recommendation.FinalUrgency is { } newUrgency && (decision == HumanDecision.Approved || decision == HumanDecision.Overridden))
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
            Details = $"Decision {decision}; final urgency {recommendation.FinalUrgency?.ToString() ?? "none"}; reason: {reason ?? "none"}"
        });

        return recommendation;
    }
}
