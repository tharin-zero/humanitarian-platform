using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class ShelterRepository : IShelterRepository
{

    public async Task<bool> TryAdmitAsync(Guid shelterId, int people)
    {
        if (people <= 0)
            return false;

        var affected = await _context.Shelters
            .Where(s => s.Id == shelterId
                && s.IsOpen
                && s.Availability == Domain.Enums.ShelterAvailability.Available
                && s.Capacity - s.CurrentOccupancy >= people)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(
                    s => s.CurrentOccupancy,
                    s => s.CurrentOccupancy + people));

        return affected == 1;
    }

    private readonly AppDbContext _context;

    public ShelterRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Shelter?> GetByIdAsync(Guid id)
    {
        return await _context.Shelters.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<List<Shelter>> GetOpenAsync()
    {
        return await _context.Shelters
            .Where(s => s.IsOpen && s.Availability == Domain.Enums.ShelterAvailability.Available)
            .ToListAsync();
    }

    public async Task UpdateAsync(Shelter shelter)
    {
        _context.Shelters.Update(shelter);
        await _context.SaveChangesAsync();
    }
}
