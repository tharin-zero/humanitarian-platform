using Application.DTOs;

namespace Application.Interfaces;

public interface INotificationQueue
{
    ValueTask EnqueueAsync(
        NotificationJob job,
        CancellationToken cancellationToken = default
    );

    IAsyncEnumerable<NotificationJob> ReadAllAsync(
        CancellationToken cancellationToken
    );
}