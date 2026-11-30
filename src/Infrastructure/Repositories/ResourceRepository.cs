using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class ResourceRepository : IResourceRepository
{

    public async Task<bool> TryAllocateAsync(Guid resourceId, int quantity)
    {
        if (quantity <= 0)
            return false;

        var affected = await _context.Resources
            .Where(r => r.Id == resourceId
                && r.QuantityAvailable >= quantity)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(
                    r => r.QuantityAvailable,
                    r => r.QuantityAvailable - quantity));

        return affected == 1;
    }


    private readonly AppDbContext _context;

    public ResourceRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Resource?> GetByIdAsync(Guid id)
    {
        return await _context.Resources.AsNoTracking().FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<List<Resource>> GetByCategoryAsync(ResourceCategory category)
    {
        return await _context.Resources
            .Where(r => r.Category == category)
            .ToListAsync();
    }

    public async Task AddMovementAsync(ResourceMovement movement)
    {
        _context.ResourceMovements.Add(movement);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Resource resource)
    {
        _context.Resources.Update(resource);
        await _context.SaveChangesAsync();
    }
}
