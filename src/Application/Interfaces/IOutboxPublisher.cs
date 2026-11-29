namespace Application.Interfaces;
public interface IOutboxPublisher
{
    Task PublishAsync<T>(string eventType, T payload, CancellationToken cancellationToken = default);
}
