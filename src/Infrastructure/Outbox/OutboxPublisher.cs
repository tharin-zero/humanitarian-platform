using System.Text.Json;
using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Persistence;
namespace Infrastructure.Outbox;
public sealed class OutboxPublisher : IOutboxPublisher
{
    private readonly AppDbContext _db;
    public OutboxPublisher(AppDbContext db) => _db = db;
    public async Task PublishAsync<T>(string eventType, T payload, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(eventType) || eventType.Length > 150)
            throw new ArgumentException("A valid event type is required.", nameof(eventType));
        var json = JsonSerializer.Serialize(payload);
        if (json.Length > 100_000) throw new ArgumentException("Outbox payload is too large.", nameof(payload));
        _db.OutboxMessages.Add(new OutboxMessage {
            Id = Guid.NewGuid(), EventType = eventType, Payload = json,
            Status = "Pending", OccurredAt = DateTime.UtcNow, NextAttemptAt = DateTime.UtcNow
        });
        await _db.SaveChangesAsync(cancellationToken);
    }
}
