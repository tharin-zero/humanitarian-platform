using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;

namespace Application.Services;

public class NotificationService
{
    private readonly INotificationRepository _repository;

    public NotificationService(INotificationRepository repository)
    {
        _repository = repository;
    }

    public async Task CreateAsync(NotificationJob job)
    {
        var notification = new Notification
        {
            UserId = job.UserId,
            Title = job.Title,
            Message = job.Message,
            DeduplicationKey = job.DeduplicationKey,
            CreatedAt = DateTime.UtcNow
        };

        await _repository.AddIfNotExistsAsync(notification);
    }

    public async Task<List<NotificationDto>> GetMineAsync(Guid userId)
    {
        var notifications = await _repository.GetByUserIdAsync(userId);

        return notifications
            .Select(NotificationDto.From)
            .ToList();
    }
}