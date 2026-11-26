using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class ShelterRepository : IShelterRepository
{
    private readonly AppDbContext _context;

    public ShelterRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Shelter>> GetOpenAsync()
    {
        return await _context.Shelters
            .Where(s => s.IsOpen)
            .ToListAsync();
    }

    public async Task UpdateAsync(Shelter shelter)
    {
        _context.Shelters.Update(shelter);
        await _context.SaveChangesAsync();
    }
}
