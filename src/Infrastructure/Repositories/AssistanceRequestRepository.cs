using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class AssistanceRequestRepository : IAssistanceRequestRepository
{
    private readonly AppDbContext _context;

    public AssistanceRequestRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(AssistanceRequest request)
    {
        _context.AssistanceRequests.Add(request);
        await _context.SaveChangesAsync();
    }

    public async Task<AssistanceRequest?> GetByIdAsync(Guid id)
    {
        return await _context.AssistanceRequests.FindAsync(id);
    }

    public async Task<List<AssistanceRequest>> GetByUserAsync(Guid userId)
    {
        return await _context.AssistanceRequests
            .Where(r => r.RequestedByUserId == userId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<AssistanceRequest>> GetByCrisisAsync(Guid crisisEventId)
    {
        return await _context.AssistanceRequests
            .Where(r => r.CrisisEventId == crisisEventId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    public async Task<(List<AssistanceRequest> Items, int TotalCount)> GetPageAsync(
        RequestStatus? status,
        UrgencyLevel? urgency,
        Guid? crisisEventId,
        ResourceCategory? aidNeeded,
        int page,
        int pageSize)
    {
        var query = _context.AssistanceRequests
            .AsNoTracking()
            .Include(r => r.RequestedByUser)
            .AsQueryable();

        if (status.HasValue) query = query.Where(r => r.Status == status.Value);
        if (urgency.HasValue) query = query.Where(r => r.Urgency == urgency.Value);
        if (crisisEventId.HasValue) query = query.Where(r => r.CrisisEventId == crisisEventId.Value);
        if (aidNeeded.HasValue) query = query.Where(r => r.AidNeeded == aidNeeded.Value);

        var totalCount = await query.CountAsync();
        var items = await query
            .OrderByDescending(r => r.CreatedAt)
            .ThenBy(r => r.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task UpdateAsync(AssistanceRequest request)
    {
        _context.AssistanceRequests.Update(request);
        await _context.SaveChangesAsync();
    }
}