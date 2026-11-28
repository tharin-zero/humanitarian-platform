using Application.Interfaces;
using Domain.Entities;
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

    public async Task UpdateAsync(AssistanceRequest request)
    {
        _context.AssistanceRequests.Update(request);
        await _context.SaveChangesAsync();
    }
}