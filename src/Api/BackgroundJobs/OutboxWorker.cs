using System.Text.Json;
using Application.DTOs;
using Application.Interfaces;
using Application.Integrations;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Api.BackgroundJobs;

public sealed class OutboxWorker : BackgroundService
{
    private const int MaxAttempts = 8;

    public static TimeSpan ComputeBackoff(int attempt)
    {
        if (attempt <= 0) throw new ArgumentOutOfRangeException(nameof(attempt));
        var seconds = Math.Min(3600d, 5d * Math.Pow(2d, attempt - 1));
        return TimeSpan.FromSeconds(seconds);
    }

    public static string GetFailureStatus(int attempts) =>
        attempts >= MaxAttempts ? "DeadLetter" : "Pending";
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

        var claimedId = await ClaimNextAsync(db, now, token);
        if (claimedId is null) return false;
        var item = await db.OutboxMessages.SingleAsync(x => x.Id == claimedId, token);

        try
        {
            if (item.EventType != "NotificationRequested")
                throw new InvalidOperationException($"Unsupported outbox event type: {item.EventType}");

            var job = JsonSerializer.Deserialize<NotificationJob>(item.Payload)
                ?? throw new InvalidOperationException("Outbox notification payload is invalid.");

            await DeliverAsync(
                db,
                scope.ServiceProvider.GetRequiredService<INotificationRepository>(),
                scope.ServiceProvider.GetRequiredService<IEmailSender>(),
                scope.ServiceProvider.GetRequiredService<ISmsSender>(),
                scope.ServiceProvider.GetRequiredService<IAuditRepository>(),
                item,
                job,
                token);

            item.Status = "Processed";
            item.ProcessedAt = DateTime.UtcNow;
            item.LockedUntil = null;
            if (item.LastError != "Skipped: user preference") item.LastError = null;
            await db.SaveChangesAsync(token);
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
            // Lease expiry permits recovery after shutdown without treating cancellation as a delivery failure.
            throw;
        }
        catch (Exception ex)
        {
            RecordFailure(item, ex, DateTime.UtcNow);
            await db.SaveChangesAsync(token);
            _logger.LogWarning(ex, "Outbox message {OutboxId} failed on attempt {Attempt}.", item.Id, item.Attempts);
        }

        return true;
    }

    public static async Task DeliverAsync(
        AppDbContext db,
        INotificationRepository notifications,
        IEmailSender emailSender,
        ISmsSender smsSender,
        IAuditRepository audit,
        OutboxMessage item,
        NotificationJob job,
        CancellationToken token)
    {
        var recipient = await db.Users.AsNoTracking()
            .Where(x => x.Id == job.UserId && x.IsActive)
            .Select(x => new
            {
                x.Email,
                x.PhoneNumber,
                x.EmailNotificationsEnabled,
                x.SmsNotificationsEnabled,
                x.RequestStatusNotificationsEnabled
            })
            .SingleOrDefaultAsync(token);
        if (recipient is null)
            throw new InvalidOperationException("Notification recipient does not exist or is inactive.");

        if (job.Category == "RequestStatus" && !recipient.RequestStatusNotificationsEnabled)
        {
            await audit.AddAsync(new AuditEvent
            {
                Action = "NotificationSuppressed",
                EntityType = nameof(OutboxMessage),
                EntityId = item.Id,
                PerformedByUserId = job.UserId,
                Details = $"Suppressed {job.Category} notification for {job.UserId}: {job.DeduplicationKey}."
            });

            item.Status = "Processed";
            item.ProcessedAt = DateTime.UtcNow;
            item.LockedUntil = null;
            item.LastError = "Skipped: user preference";
            await db.SaveChangesAsync(token);
            return;
        }

        await notifications.AddIfNotExistsAsync(new Notification
        {
            UserId = job.UserId,
            Title = job.Title,
            Message = job.Message,
            DeduplicationKey = job.DeduplicationKey,
            CreatedAt = DateTime.UtcNow
        });

        if (recipient.EmailNotificationsEnabled && item.EmailSentAt is null)
        {
            await emailSender.SendAsync(new EmailMessage(recipient.Email, job.Title, job.Message), token);
            item.EmailSentAt = DateTime.UtcNow;
            await db.SaveChangesAsync(token);
        }

        if (recipient.SmsNotificationsEnabled && !string.IsNullOrWhiteSpace(recipient.PhoneNumber) && item.SmsSentAt is null)
        {
            var smsBody = string.IsNullOrWhiteSpace(job.Title) ? job.Message : $"{job.Title}: {job.Message}";
            await smsSender.SendAsync(new SmsMessage(recipient.PhoneNumber, smsBody), token);
            item.SmsSentAt = DateTime.UtcNow;
            await db.SaveChangesAsync(token);
        }
    }

    internal static async Task<Guid?> ClaimNextAsync(AppDbContext db, DateTime now, CancellationToken token)
    {
        // A conditional update is the concurrency boundary: only the worker
        // that changes the row may deliver it. Expired processing leases recover here.
        var candidate = await db.OutboxMessages
            .AsNoTracking()
            .Where(x => (x.Status == "Pending" && x.NextAttemptAt <= now) ||
                        (x.Status == "Processing" && x.LockedUntil <= now))
            .OrderBy(x => x.OccurredAt)
            .ThenBy(x => x.Id)
            .Select(x => new { x.Id })
            .FirstOrDefaultAsync(token);

        if (candidate is null) return null;

        var lockUntil = now.AddMinutes(2);
        var claimed = await db.OutboxMessages
            .Where(x => x.Id == candidate.Id &&
                        ((x.Status == "Pending" && x.NextAttemptAt <= now) ||
                         (x.Status == "Processing" && x.LockedUntil <= now)))
            .ExecuteUpdateAsync(update => update
                .SetProperty(x => x.Status, "Processing")
                .SetProperty(x => x.Attempts, x => x.Attempts + 1)
                .SetProperty(x => x.LockedUntil, lockUntil), token);

        return claimed == 1 ? candidate.Id : null;
    }

    internal static void RecordFailure(OutboxMessage item, Exception exception, DateTime now)
    {
        item.LastError = exception.Message.Length > 2000 ? exception.Message[..2000] : exception.Message;
        item.LockedUntil = null;
        item.Status = GetFailureStatus(item.Attempts);
        if (item.Status == "Pending") item.NextAttemptAt = now.Add(ComputeBackoff(item.Attempts));
    }
}
