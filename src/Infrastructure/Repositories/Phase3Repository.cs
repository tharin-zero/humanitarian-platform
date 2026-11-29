using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public sealed class Phase3Repository : IPhase3Repository
{
    private readonly AppDbContext _db;
    public Phase3Repository(AppDbContext db) => _db = db;

    public Task<List<Shelter>> GetSheltersAsync(bool includeUnavailable) =>
        _db.Shelters.Include(s => s.Facilities)
            .Where(s => includeUnavailable || (s.IsOpen && s.Availability == ShelterAvailability.Available))
            .OrderBy(s => s.Name).ToListAsync();

    public Task<Shelter?> GetShelterAsync(Guid id) =>
        _db.Shelters.AsNoTracking().Include(s => s.Facilities).FirstOrDefaultAsync(s => s.Id == id);

    public async Task AddShelterAsync(Shelter shelter) { _db.Shelters.Add(shelter); await _db.SaveChangesAsync(); }
    public async Task SaveShelterAsync(Shelter shelter) { _db.Shelters.Update(shelter); await _db.SaveChangesAsync(); }

    public async Task<bool> TryUpdateShelterAsync(Shelter shelter)
    {
        // Atomically enforce that the new capacity still covers current occupancy.
        var affected = await _db.Shelters
            .Where(s => s.Id == shelter.Id && s.CurrentOccupancy <= shelter.Capacity)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(s => s.Name, shelter.Name)
                .SetProperty(s => s.Address, shelter.Address)
                .SetProperty(s => s.Latitude, shelter.Latitude)
                .SetProperty(s => s.Longitude, shelter.Longitude)
                .SetProperty(s => s.Capacity, shelter.Capacity)
                .SetProperty(s => s.Availability, shelter.Availability)
                .SetProperty(s => s.WheelchairAccessible, shelter.WheelchairAccessible));

        if (affected != 1)
            return false;

        var existingFacilities = await _db.ShelterFacilities
            .Where(f => f.ShelterId == shelter.Id)
            .ToListAsync();
        _db.ShelterFacilities.RemoveRange(existingFacilities);
        _db.ShelterFacilities.AddRange(shelter.Facilities.Select(f => new ShelterFacility
        {
            ShelterId = shelter.Id,
            Name = f.Name
        }));
        await _db.SaveChangesAsync();
        return true;
    }
    public async Task DeleteShelterAsync(Shelter shelter)
    {
        _db.ShelterFacilities.RemoveRange(shelter.Facilities);
        _db.Shelters.Remove(shelter);
        await _db.SaveChangesAsync();
    }

    public Task<List<Resource>> GetResourcesAsync(ResourceCategory? category, bool lowStockOnly)
    {
        var q = _db.Resources.AsQueryable();
        if (category.HasValue) q = q.Where(r => r.Category == category.Value);
        if (lowStockOnly) q = q.Where(r => r.QuantityAvailable <= r.ReorderLevel);
        return q.OrderBy(r => r.Name).ToListAsync();
    }

    public Task<Resource?> GetResourceAsync(Guid id) =>
        _db.Resources.AsNoTracking().FirstOrDefaultAsync(r => r.Id == id);
    public async Task AddResourceAsync(Resource resource) { _db.Resources.Add(resource); await _db.SaveChangesAsync(); }
    public async Task SaveResourceAsync(Resource resource) { _db.Resources.Update(resource); await _db.SaveChangesAsync(); }
    public async Task DeleteResourceAsync(Resource resource) { _db.Resources.Remove(resource); await _db.SaveChangesAsync(); }
    public async Task AddMovementAsync(ResourceMovement movement) { _db.ResourceMovements.Add(movement); await _db.SaveChangesAsync(); }
    public Task<List<ResourceMovement>> GetMovementsAsync(Guid resourceId) =>
        _db.ResourceMovements.Where(m => m.ResourceId == resourceId).OrderByDescending(m => m.OccurredAt).ToListAsync();

    public async Task<bool> TryAddStockAsync(Guid resourceId, int quantity)
    {
        if (quantity <= 0) return false;

        // Keep the addition atomic and prevent integer overflow.
        var maximumExistingQuantity = int.MaxValue - quantity;
        var rows = await _db.Resources
            .Where(r => r.Id == resourceId && r.QuantityAvailable <= maximumExistingQuantity)
            .ExecuteUpdateAsync(s => s.SetProperty(
                r => r.QuantityAvailable,
                r => r.QuantityAvailable + quantity));

        return rows == 1;
    }

    public async Task<bool> TryDispatchAsync(Guid resourceId, int quantity)
    {
        if (quantity <= 0) return false;
        var rows = await _db.Resources.Where(r => r.Id == resourceId && r.QuantityAvailable >= quantity)
            .ExecuteUpdateAsync(s => s.SetProperty(r => r.QuantityAvailable, r => r.QuantityAvailable - quantity));
        return rows == 1;
    }
}
