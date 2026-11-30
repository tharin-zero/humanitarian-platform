using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class AllocationRepository : IAllocationRepository
{
    private readonly AppDbContext _context;

    public AllocationRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Allocation allocation)
    {
        _context.Allocations.Add(allocation);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Allocation>> GetByRequestAsync(Guid requestId)
    {
        return await _context.Allocations
            .AsNoTracking()
            .Include(a => a.Shelter)
            .Include(a => a.Resource)
            .Where(a => a.AssistanceRequestId == requestId)
            .OrderBy(a => a.AllocatedAt)
            .ToListAsync();
    }
}
