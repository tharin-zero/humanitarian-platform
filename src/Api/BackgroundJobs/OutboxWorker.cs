using System.Text.Json;
using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Api.BackgroundJobs;

public sealed class OutboxWorker : BackgroundService
{
    private const int MaxAttempts = 8;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<OutboxWorker> _logger;

    public OutboxWorker(IServiceScopeFactory scopeFactory, ILogger<OutboxWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var processed = await ProcessOneAsync(stoppingToken);
                if (!processed) await Task.Delay(TimeSpan.FromSeconds(2), stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { break; }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Outbox worker cycle failed.");
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }
    }

    private async Task<bool> ProcessOneAsync(CancellationToken token)
    {
        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var now = DateTime.UtcNow;

        var item = await db.OutboxMessages
            .Where(x => (x.Status == "Pending" && x.NextAttemptAt <= now) || (x.Status == "Processing" && x.LockedUntil <= now))
            .OrderBy(x => x.OccurredAt)
            .FirstOrDefaultAsync(token);

        if (item is null) return false;

        item.Status = "Processing";
        item.Attempts++;
        item.LockedUntil = now.AddMinutes(2);
        await db.SaveChangesAsync(token);

        try
        {
            if (item.EventType != "NotificationRequested")
                throw new InvalidOperationException($"Unsupported outbox event type: {item.EventType}");

            var job = JsonSerializer.Deserialize<NotificationJob>(item.Payload)
                ?? throw new InvalidOperationException("Outbox notification payload is invalid.");

            var repository = scope.ServiceProvider.GetRequiredService<INotificationRepository>();
            await repository.AddIfNotExistsAsync(new Notification
            {
                UserId = job.UserId,
                Title = job.Title,
                Message = job.Message,
                DeduplicationKey = job.DeduplicationKey,
                CreatedAt = DateTime.UtcNow
            });

            item.Status = "Processed";
            item.ProcessedAt = DateTime.UtcNow;
            item.LockedUntil = null;
            item.LastError = null;
            await db.SaveChangesAsync(token);
        }
        catch (Exception ex)
        {
            item.LastError = ex.Message.Length > 2000 ? ex.Message[..2000] : ex.Message;
            item.LockedUntil = null;
            item.Status = item.Attempts >= MaxAttempts ? "DeadLetter" : "Pending";
            item.NextAttemptAt = DateTime.UtcNow.AddSeconds(Math.Min(3600, Math.Pow(2, item.Attempts) * 5));
            await db.SaveChangesAsync(token);
            _logger.LogWarning(ex, "Outbox message {OutboxId} failed on attempt {Attempt}.", item.Id, item.Attempts);
        }

        return true;
    }
}
