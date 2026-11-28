using Domain.Enums;

namespace Application.DTOs;

// Human decision on the latest AI recommendation for a request.
// FinalUrgency is required for Overridden and ignored for Approved and Rejected.
public record ReviewRecommendationDto(HumanDecision Decision, UrgencyLevel? FinalUrgency, string? Reason);
