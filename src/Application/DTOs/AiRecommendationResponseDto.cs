using Domain.Entities;
using Domain.Enums;

namespace Application.DTOs;

// What the API returns for an AI recommendation. Hides the reviewer's user id.
public record AiRecommendationResponseDto(
    Guid Id,
    Guid AssistanceRequestId,
    UrgencyLevel SuggestedUrgency,
    double Confidence,
    string Rationale,
    DateTime CreatedAt,
    HumanDecision Decision,
    UrgencyLevel? FinalUrgency,
    string? ReviewReason,
    DateTime? ReviewedAt)
{
    public static AiRecommendationResponseDto From(AiRecommendation r) => new(
        r.Id, r.AssistanceRequestId, r.SuggestedUrgency, r.Confidence, r.Rationale,
        r.CreatedAt, r.Decision, r.FinalUrgency, r.ReviewReason, r.ReviewedAt);
}
