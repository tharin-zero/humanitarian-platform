using System.Threading.Channels;
using Application.DTOs;
using Application.Interfaces;

namespace Infrastructure.BackgroundJobs;

public class NotificationQueue : INotificationQueue
{
    private readonly Channel<NotificationJob> _channel;

    public NotificationQueue()
    {
        var options = new BoundedChannelOptions(1000)
        {
            FullMode = BoundedChannelFullMode.Wait,
            SingleReader = true,
            SingleWriter = false
        };

        _channel = Channel.CreateBounded<NotificationJob>(options);
    }

    public ValueTask EnqueueAsync(
        NotificationJob job,
        CancellationToken cancellationToken = default)
    {
        return _channel.Writer.WriteAsync(job, cancellationToken);
    }

    public IAsyncEnumerable<NotificationJob> ReadAllAsync(
        CancellationToken cancellationToken)
    {
        return _channel.Reader.ReadAllAsync(cancellationToken);
    }
}