using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class OrganisationRepository : IOrganisationRepository
{
    private readonly AppDbContext _context;

    public OrganisationRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Organisation organisation)
    {
        _context.Organisations.Add(organisation);
        await _context.SaveChangesAsync();
    }

    public Task<Organisation?> GetByIdAsync(Guid id) =>
        _context.Organisations.FirstOrDefaultAsync(o => o.Id == id);

    public async Task<List<Organisation>> GetAllAsync(bool verifiedAndActiveOnly)
    {
        var query = _context.Organisations.AsNoTracking();

        if (verifiedAndActiveOnly)
            query = query.Where(o => o.Status == OrganisationStatus.Verified);

        return await query.OrderBy(o => o.Name).ToListAsync();
    }

    public async Task UpdateAsync(Organisation organisation)
    {
        _context.Organisations.Update(organisation);
        await _context.SaveChangesAsync();
    }

    public Task<bool> RegistrationNumberExistsAsync(string registrationNumber, Guid? excludingId = null)
    {
        var query = _context.Organisations
            .Where(o => o.RegistrationNumber == registrationNumber);

        if (excludingId.HasValue)
            query = query.Where(o => o.Id != excludingId.Value);

        return query.AnyAsync();
    }
}
