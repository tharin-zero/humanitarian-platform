using Domain.Entities;
using Domain.Enums;

namespace Application.Interfaces;

public record UrgencySuggestion(UrgencyLevel Urgency, double Confidence, string Rationale);

// Suggests an urgency for a request. Implementations can be rule-based or call a model.
public interface IUrgencyClassifier
{
    Task<UrgencySuggestion> SuggestAsync(AssistanceRequest request);
}
