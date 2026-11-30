using Domain.Entities;

namespace Application.Interfaces;

public interface IShelterRepository
{
    Task<List<Shelter>> GetOpenAsync();
    Task<Shelter?> GetByIdAsync(Guid id);
    Task UpdateAsync(Shelter shelter);
    Task<bool> TryAdmitAsync(Guid shelterId, int people);
}
