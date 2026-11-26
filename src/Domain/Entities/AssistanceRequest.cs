using Domain.Enums;

namespace Domain.Entities;

public class AssistanceRequest
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public ResourceCategory AidNeeded { get; set; }
    public int PeopleAffected { get; set; } = 1;
    public UrgencyLevel Urgency { get; set; } = UrgencyLevel.Medium;
    public RequestStatus Status { get; private set; } = RequestStatus.Submitted;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public DateTime CreatedAt { get; set; }

    public Guid RequestedByUserId { get; set; }
    public User? RequestedByUser { get; set; }

    public Guid CrisisEventId { get; set; }
    public CrisisEvent? CrisisEvent { get; set; }
        private static readonly Dictionary<RequestStatus, RequestStatus[]> AllowedTransitions = new()
    {
        [RequestStatus.Submitted]   = new[] { RequestStatus.UnderReview },
        [RequestStatus.UnderReview] = new[] { RequestStatus.Approved, RequestStatus.Rejected },
        [RequestStatus.Approved]    = new[] { RequestStatus.InProgress },
        [RequestStatus.InProgress]  = new[] { RequestStatus.Completed },
        [RequestStatus.Rejected]    = Array.Empty<RequestStatus>(),
        [RequestStatus.Completed]   = Array.Empty<RequestStatus>()
    };

    public bool CanMoveTo(RequestStatus next)
    {
        return AllowedTransitions[Status].Contains(next);
    }

    public void ChangeStatus(RequestStatus next)
    {
        if (!CanMoveTo(next))
            throw new InvalidOperationException($"Cannot change status from {Status} to {next}.");

        Status = next;
    }
}