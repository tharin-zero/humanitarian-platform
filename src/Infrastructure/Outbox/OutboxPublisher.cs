using System.Text.Json;
using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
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
        var deduplicationKey = payload is NotificationJob notificationJob
            ? notificationJob.DeduplicationKey
            : null;
        var message = new OutboxMessage {
            Id = Guid.NewGuid(), EventType = eventType, Payload = json,
            Status = "Pending", OccurredAt = DateTime.UtcNow, NextAttemptAt = DateTime.UtcNow,
            DeduplicationKey = deduplicationKey
        };
        _db.OutboxMessages.Add(message);
        try
        {
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException) when (deduplicationKey is not null)
        {
            _db.Entry(message).State = EntityState.Detached;
            if (!await _db.OutboxMessages.AnyAsync(
                    x => x.EventType == eventType && x.DeduplicationKey == deduplicationKey,
                    cancellationToken))
                throw;
        }
    }
}
