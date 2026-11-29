using System.Globalization;
using System.Text;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.AI;

public sealed class Phase6DecisionSupportService
{
    private readonly AppDbContext _db;
    public Phase6DecisionSupportService(AppDbContext db) => _db = db;

    private async Task EnsureStaff(Guid actorId)
    {
        var user = await _db.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Id == actorId);
        if (user is null || !user.IsActive || user.Role is not (UserRole.Admin or UserRole.Coordinator))
            throw new UnauthorizedAccessException("Active Coordinators and Administrators only.");
    }

    public async Task<object> FindDuplicates(Guid requestId, Guid actorId)
    {
        await EnsureStaff(actorId);
        var source = await _db.AssistanceRequests.AsNoTracking().FirstOrDefaultAsync(x => x.Id == requestId);
        if (source is null) throw new KeyNotFoundException("Assistance request not found.");
        var candidates = await _db.AssistanceRequests.AsNoTracking()
            .Where(x => x.Id != requestId && x.CrisisEventId == source.CrisisEventId && x.AidNeeded == source.AidNeeded)
            .ToListAsync();
        var results = candidates.Select(x => new
        {
            requestId = x.Id,
            x.Title,
            x.Status,
            similarity = Similarity(source.Title + " " + source.Description, x.Title + " " + x.Description),
            distanceKm = DistanceKm(source.Latitude, source.Longitude, x.Latitude, x.Longitude)
        }).Where(x => x.similarity >= 0.30 || x.distanceKm <= 0.5)
          .OrderByDescending(x => x.similarity).ThenBy(x => x.distanceKm).ToList();
        return new { sourceRequestId = requestId, possibleDuplicates = results, requiresHumanConfirmation = true };
    }

    public async Task<object> MatchResources(Guid requestId, Guid actorId, int quantity = 1)
    {
        await EnsureStaff(actorId);
        if (quantity < 1 || quantity > 100000) throw new ArgumentOutOfRangeException(nameof(quantity));
        var request = await _db.AssistanceRequests.AsNoTracking().FirstOrDefaultAsync(x => x.Id == requestId);
        if (request is null) throw new KeyNotFoundException("Assistance request not found.");
        var resources = await _db.Resources.AsNoTracking().Where(x => x.Category == request.AidNeeded && x.QuantityAvailable > 0).ToListAsync();
        var ranked = resources.Select(r => new
        {
            resourceId = r.Id, r.Name, r.Category, r.Unit,
            available = r.QuantityAvailable,
            canFulfil = r.QuantityAvailable >= quantity,
            distanceKm = DistanceKm(request.Latitude, request.Longitude, r.Latitude, r.Longitude),
            score = Math.Round((r.QuantityAvailable >= quantity ? 60 : 0) + 40.0 / (1.0 + DistanceKm(request.Latitude, request.Longitude, r.Latitude, r.Longitude)), 2)
        }).OrderByDescending(x => x.canFulfil).ThenByDescending(x => x.score).ToList();
        return new { requestId, requestedCategory = request.AidNeeded, requestedQuantity = quantity, recommendations = ranked.Take(5), alternatives = ranked.Skip(5).Take(5), allocationIsNotAutomatic = true };
    }

    public async Task<object> Forecast(Guid actorId, Guid? crisisEventId, int days = 30)
    {
        await EnsureStaff(actorId);
        if (days < 7 || days > 90) throw new ArgumentOutOfRangeException(nameof(days), "Forecast horizon must be 7–90 days.");
        var since = DateTime.UtcNow.AddDays(-90);
        var query = _db.AssistanceRequests.AsNoTracking().Where(x => x.CreatedAt >= since);
        if (crisisEventId.HasValue) query = query.Where(x => x.CrisisEventId == crisisEventId.Value);
        var rows = await query.GroupBy(x => x.AidNeeded).Select(g => new { Category = g.Key, Count = g.Count() }).ToListAsync();
        var data = Enum.GetValues<ResourceCategory>().Select(category =>
        {
            var count = rows.FirstOrDefault(x => x.Category == category)?.Count ?? 0;
            var daily = count / 90.0;
            return new { category, historicalRequestsLast90Days = count, estimatedRequests = (int)Math.Ceiling(daily * days), method = "90-day average request rate", confidence = count < 5 ? "Low" : count < 20 ? "Moderate" : "Higher" };
        }).ToList();
        return new { generatedAtUtc = DateTime.UtcNow, horizonDays = days, crisisEventId, forecast = data, note = "Baseline statistical estimate, not a machine-learning prediction. Validate against local conditions." };
    }

    public async Task<object> ScanSuspiciousActivity(Guid actorId)
    {
        await EnsureStaff(actorId);
        var since = DateTime.UtcNow.AddHours(-24);
        var recentRequests = await _db.AssistanceRequests.AsNoTracking().Where(x => x.CreatedAt >= since).ToListAsync();
        var flags = new List<object>();
        foreach (var group in recentRequests.GroupBy(x => x.RequestedByUserId).Where(g => g.Count() >= 5))
        {
            var id = Guid.NewGuid();
            _db.AuditEvents.Add(new AuditEvent { Id = id, Action = "SuspiciousActivityFlagged", EntityType = nameof(AssistanceRequest), EntityId = group.OrderByDescending(x => x.CreatedAt).First().Id, PerformedByUserId = actorId, Details = $"User {group.Key} submitted {group.Count()} requests in 24 hours. Review required." });
            flags.Add(new { flagId = id, category = "HighRequestFrequency", userId = group.Key, count = group.Count(), reviewRequired = true });
        }
        var largeDonations = await _db.Donations.AsNoTracking().Where(x => x.CreatedAt >= since && x.Amount >= 1000000m).ToListAsync();
        foreach (var donation in largeDonations)
        {
            var id = Guid.NewGuid();
            _db.AuditEvents.Add(new AuditEvent { Id = id, Action = "SuspiciousActivityFlagged", EntityType = nameof(Donation), EntityId = donation.Id, PerformedByUserId = actorId, Details = $"Donation amount {donation.Amount} {donation.Currency} exceeds the review threshold. Verify donation details." });
            flags.Add(new { flagId = id, category = "LargeDonation", donationId = donation.Id, amount = donation.Amount, currency = donation.Currency, reviewRequired = true });
        }
        if (flags.Count > 0) await _db.SaveChangesAsync();
        return new { scannedAtUtc = DateTime.UtcNow, windowHours = 24, flags, note = "Flags are indicators for human review, not proof of misconduct." };
    }

    public async Task<object> TranslatePhrase(Guid actorId, string phraseKey, string language)
    {
        await EnsureStaff(actorId);
        var translations = new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase)
        {
            ["request_received"] = new() { ["en"] = "Your assistance request has been received.", ["si"] = "ඔබගේ ආධාර ඉල්ලීම ලැබී ඇත.", ["ta"] = "உங்கள் உதவி கோரிக்கை பெறப்பட்டது." },
            ["request_under_review"] = new() { ["en"] = "Your assistance request is under review.", ["si"] = "ඔබගේ ආධාර ඉල්ලීම සමාලෝචනය කරමින් පවතී.", ["ta"] = "உங்கள் உதவி கோரிக்கை பரிசீலனையில் உள்ளது." },
            ["aid_approved"] = new() { ["en"] = "Your assistance request has been approved.", ["si"] = "ඔබගේ ආධාර ඉල්ලීම අනුමත කර ඇත.", ["ta"] = "உங்கள் உதவி கோரிக்கை அங்கீகரிக்கப்பட்டது." },
            ["aid_unavailable"] = new() { ["en"] = "The requested assistance is currently unavailable.", ["si"] = "ඉල්ලා ඇති ආධාරය දැනට ලබා ගත නොහැක.", ["ta"] = "கோரப்பட்ட உதவி தற்போது கிடைக்கவில்லை." }
        };
        if (!translations.TryGetValue(phraseKey, out var values)) throw new KeyNotFoundException("Unknown phrase key.");
        if (!values.TryGetValue(language, out var translated)) throw new ArgumentException("Supported languages are en, si and ta.");
        return new { phraseKey, language, text = translated, source = "Built-in reviewed phrase catalogue", supportsFreeTextTranslation = false };
    }

    private static double DistanceKm(double lat1, double lon1, double lat2, double lon2)
    {
        const double r = 6371;
        var dLat = (lat2-lat1) * Math.PI / 180; var dLon = (lon2-lon1) * Math.PI / 180;
        var a = Math.Sin(dLat/2)*Math.Sin(dLat/2) + Math.Cos(lat1*Math.PI/180)*Math.Cos(lat2*Math.PI/180)*Math.Sin(dLon/2)*Math.Sin(dLon/2);
        return 2*r*Math.Atan2(Math.Sqrt(a), Math.Sqrt(1-a));
    }
    private static double Similarity(string a, string b)
    {
        static HashSet<string> Words(string s) => s.Normalize(NormalizationForm.FormKC).ToLowerInvariant().Split(new[] { ' ', '\t', '\r', '\n', '.', ',', ';', ':', '-', '_' }, StringSplitOptions.RemoveEmptyEntries).Where(x => x.Length > 2).ToHashSet();
        var x = Words(a); var y = Words(b); if (x.Count == 0 || y.Count == 0) return 0;
        return (double)x.Intersect(y).Count() / x.Union(y).Count();
    }
}
