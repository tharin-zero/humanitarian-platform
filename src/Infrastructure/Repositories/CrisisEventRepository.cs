
using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class CrisisEventRepository : ICrisisEventRepository
{
    private readonly AppDbContext _context;

    public CrisisEventRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(CrisisEvent crisisEvent)
    {
        _context.CrisisEvents.Add(crisisEvent);
        await _context.SaveChangesAsync();
    }

    public async Task<CrisisEvent?> GetByIdAsync(Guid id)
    {
        return await _context.CrisisEvents
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<List<CrisisEvent>> GetAllAsync(bool activeOnly)
    {
        var query = _context.CrisisEvents.AsNoTracking();

        if (activeOnly)
        {
            query = query.Where(c => c.IsActive);
        }

        return await query
            .OrderByDescending(c => c.StartedAt)
            .ToListAsync();
    }

    public async Task UpdateAsync(CrisisEvent crisisEvent)
    {
        _context.CrisisEvents.Update(crisisEvent);
        await _context.SaveChangesAsync();
    }
}
