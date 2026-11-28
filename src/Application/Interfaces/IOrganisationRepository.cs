using Domain.Entities;
using Domain.Enums;

namespace Application.Interfaces;

public interface IOrganisationRepository
{
    Task AddAsync(Organisation organisation);
    Task<Organisation?> GetByIdAsync(Guid id);
    Task<List<Organisation>> GetAllAsync(bool verifiedAndActiveOnly);
    Task UpdateAsync(Organisation organisation);
    Task<bool> RegistrationNumberExistsAsync(string registrationNumber, Guid? excludingId = null);
}
