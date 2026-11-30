namespace Application.DTOs;

public record NotificationJob(
    Guid UserId,
    string Title,
    string Message,
    string DeduplicationKey,
    string Category = "General"
);