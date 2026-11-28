using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;

namespace Infrastructure.AI;

// Placeholder for the AI step: a fixed rule based on the number of people affected.
// No language model is called. Replace with a model-backed IUrgencyClassifier when one is chosen.
public class RuleBasedUrgencyClassifier : IUrgencyClassifier
{
    private const double FixedConfidence = 0.5;

    public Task<UrgencySuggestion> SuggestAsync(AssistanceRequest request)
    {
        var (urgency, band) = request.PeopleAffected switch
        {
            >= 100 => (UrgencyLevel.Critical, "100 or more"),
            >= 20 => (UrgencyLevel.High, "20 to 99"),
            >= 5 => (UrgencyLevel.Medium, "5 to 19"),
            _ => (UrgencyLevel.Low, "fewer than 5")
        };

        var rationale = $"Rule-based placeholder: {request.PeopleAffected} people affected ({band}).";
        return Task.FromResult(new UrgencySuggestion(urgency, FixedConfidence, rationale));
    }
}
