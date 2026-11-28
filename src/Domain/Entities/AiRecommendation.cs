using Domain.Enums;

namespace Domain.Entities;

public class AiRecommendation
{
    public Guid Id { get; set; }
    public Guid AssistanceRequestId { get; set; }

    //what the ai said
    public UrgencyLevel SuggestedUrgency { get; set; }
    public double Confidence { get; set; }
    public string Rationale { get; set ; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    //what the human did
    public HumanDecision Decision { get; private set; } = HumanDecision.Pending;
    public UrgencyLevel? FinalUrgency { get; private set; }
    public Guid? ReviewedByUserId { get; private set; }
    public string? ReviewReason { get; private set; }
    public DateTime? ReviewedAt {get; private set;}

    public void Review(HumanDecision decision, Guid reviewerId, UrgencyLevel? finalUrgency, string? reason)
    {
        if (Decision != HumanDecision.Pending)
            throw new InvalidOperationException("This recommendation has already been reviewed.");

        if (decision == HumanDecision.Pending)
            throw new ArgumentException("A review must approve, override or reject.");

        if (decision == HumanDecision.Overridden && (finalUrgency is null || string.IsNullOrWhiteSpace(reason)))
            throw new ArgumentException("An override needs a new urgency level and a reason. ");

        Decision = decision;
        FinalUrgency = decision == HumanDecision.Approved ? SuggestedUrgency : finalUrgency;
        ReviewedByUserId = reviewerId;
        ReviewReason = reason;
        ReviewedAt = DateTime.UtcNow;
            
    }
}