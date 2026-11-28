using Domain.Entities;

namespace Application.Interfaces;

public interface INotificationRepository
{
    Task AddIfNotExistsAsync(Notification notification);

    Task<List<Notification>> GetByUserIdAsync(Guid userId);
}