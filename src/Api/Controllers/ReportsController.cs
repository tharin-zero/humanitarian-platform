using Api.Security;
using Domain.Enums;
using Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Controllers;

[ApiController]
[Route("api/reports")]
[Authorize(Policy = SecurityPolicies.CoordinatorOrAdmin)]
public class ReportsController : ControllerBase
{
    private readonly AppDbContext _db;
    public ReportsController(AppDbContext db) => _db = db;

    [HttpGet("overview")]
    public async Task<IActionResult> GetOverview(CancellationToken ct)
    {
        var requests = _db.AssistanceRequests.AsNoTracking();
        var totalRequests = await requests.CountAsync(ct);
        var completed = await requests.CountAsync(x => x.Status == RequestStatus.Completed, ct);
        var rejected = await requests.CountAsync(x => x.Status == RequestStatus.Rejected, ct);
        var pending = await requests.CountAsync(x => x.Status == RequestStatus.Submitted || x.Status == RequestStatus.UnderReview, ct);
        var activeCrises = await _db.CrisisEvents.CountAsync(x => x.IsActive, ct);
        var openShelters = await _db.Shelters.CountAsync(x => x.IsOpen, ct);
        var shelterCapacity = await _db.Shelters.Select(x => (int?)x.Capacity).SumAsync(ct) ?? 0;
        var shelterOccupancy = await _db.Shelters.Select(x => (int?)x.CurrentOccupancy).SumAsync(ct) ?? 0;
        var availableResourceUnits = await _db.Resources.Select(x => (long?)x.QuantityAvailable).SumAsync(ct) ?? 0;
        var lowStockResources = await _db.Resources.CountAsync(x => x.QuantityAvailable <= x.ReorderLevel, ct);
        var activeVolunteers = await _db.Volunteers.CountAsync(x => x.Status == VolunteerStatus.Active, ct);
        var completedAssignments = await _db.VolunteerAssignments.CountAsync(x => x.Status == VolunteerAssignmentStatus.Completed, ct);
        var monetaryDonations = await _db.Donations.Where(x => x.Type == DonationType.Monetary && x.Status == DonationStatus.Received).SumAsync(x => (decimal?)x.Amount, ct) ?? 0m;

        return Ok(new
        {
            generatedAtUtc = DateTime.UtcNow,
            requests = new { total = totalRequests, completed, rejected, pending, completionRatePercent = totalRequests == 0 ? 0 : Math.Round((decimal)completed * 100 / totalRequests, 2) },
            crises = new { active = activeCrises },
            shelters = new { open = openShelters, capacity = shelterCapacity, occupied = shelterOccupancy, availableSpaces = shelterCapacity - shelterOccupancy, utilisationPercent = shelterCapacity == 0 ? 0 : Math.Round((decimal)shelterOccupancy * 100 / shelterCapacity, 2) },
            resources = new { availableUnits = availableResourceUnits, lowStockItems = lowStockResources },
            volunteers = new { active = activeVolunteers, completedAssignments },
            donations = new { receivedMonetaryTotal = monetaryDonations }
        });
    }

    [HttpGet("requests")]
    public async Task<IActionResult> GetRequestReport(
        [FromQuery] DateTime? fromUtc,
        [FromQuery] DateTime? toUtc,
        [FromQuery] string? status = null,
        [FromQuery] string? urgency = null,
        [FromQuery] string? aidNeeded = null,
        CancellationToken ct = default)
    {
        if (fromUtc.HasValue && toUtc.HasValue && fromUtc > toUtc)
            return BadRequest(new { message = "fromUtc must be earlier than or equal to toUtc." });

        RequestStatus? parsedStatus = null;
        UrgencyLevel? parsedUrgency = null;
        ResourceCategory? parsedAid = null;

        if (!string.IsNullOrWhiteSpace(status))
        {
            if (!Enum.TryParse(status, ignoreCase: true, out RequestStatus value) || !Enum.IsDefined(value))
                return BadRequest(new { message = "Invalid request status." });
            parsedStatus = value;
        }

        if (!string.IsNullOrWhiteSpace(urgency))
        {
            if (!Enum.TryParse(urgency, ignoreCase: true, out UrgencyLevel value) || !Enum.IsDefined(value))
                return BadRequest(new { message = "Invalid urgency level." });
            parsedUrgency = value;
        }

        if (!string.IsNullOrWhiteSpace(aidNeeded))
        {
            if (!Enum.TryParse(aidNeeded, ignoreCase: true, out ResourceCategory value) || !Enum.IsDefined(value))
                return BadRequest(new { message = "Invalid aid type." });
            parsedAid = value;
        }

        var query = _db.AssistanceRequests.AsNoTracking().AsQueryable();
        if (fromUtc.HasValue) query = query.Where(x => x.CreatedAt >= fromUtc.Value);
        if (toUtc.HasValue) query = query.Where(x => x.CreatedAt < toUtc.Value);
        if (parsedStatus.HasValue) query = query.Where(x => x.Status == parsedStatus.Value);
        if (parsedUrgency.HasValue) query = query.Where(x => x.Urgency == parsedUrgency.Value);
        if (parsedAid.HasValue) query = query.Where(x => x.AidNeeded == parsedAid.Value);
        var result = await query.GroupBy(x => new { x.Status, x.AidNeeded, x.Urgency })
            .Select(g => new { status = g.Key.Status, aidNeeded = g.Key.AidNeeded, urgency = g.Key.Urgency, count = g.Count(), peopleAffected = g.Sum(x => x.PeopleAffected) })
            .OrderBy(x => x.status).ThenBy(x => x.aidNeeded).ToListAsync(ct);
        return Ok(result);
    }

    [HttpGet("resources")]
    public async Task<IActionResult> GetResourceReport(CancellationToken ct)
    {
        var result = await _db.Resources.AsNoTracking()
            .Select(x => new { x.Id, x.Name, x.Category, x.Unit, available = x.QuantityAvailable, x.ReorderLevel, isLowStock = x.QuantityAvailable <= x.ReorderLevel, x.StorageLocation })
            .OrderBy(x => x.Category).ThenBy(x => x.Name).ToListAsync(ct);
        return Ok(result);
    }

    [HttpGet("volunteers")]
    public async Task<IActionResult> GetVolunteerReport(CancellationToken ct)
    {
        var result = await _db.Volunteers.AsNoTracking()
            .Select(x => new { x.Id, x.Status, assignments = x.Assignments.Count, completedAssignments = x.Assignments.Count(a => a.Status == VolunteerAssignmentStatus.Completed), verifiedAssignments = x.Assignments.Count(a => a.VerifiedAt != null) })
            .OrderBy(x => x.Status).ToListAsync(ct);
        return Ok(result);
    }
}
