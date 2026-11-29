using Application.DTOs;
using Application.Interfaces;

namespace Application.Services;

public class NotificationService
{
    private readonly INotificationRepository _repository;
    private readonly IOutboxPublisher _outbox;

    public NotificationService(INotificationRepository repository, IOutboxPublisher outbox)
    {
        _repository = repository;
        _outbox = outbox;
    }

    public async Task CreateAsync(NotificationJob job)
    {
        if (job.UserId == Guid.Empty || string.IsNullOrWhiteSpace(job.Title) ||
            string.IsNullOrWhiteSpace(job.Message) || string.IsNullOrWhiteSpace(job.DeduplicationKey))
            throw new ArgumentException("Notification details are invalid.");

        await _outbox.PublishAsync("NotificationRequested", job);
    }

    public async Task<List<NotificationDto>> GetMineAsync(Guid userId)
    {
        var notifications = await _repository.GetByUserIdAsync(userId);
        return notifications.Select(NotificationDto.From).ToList();
    }
}
