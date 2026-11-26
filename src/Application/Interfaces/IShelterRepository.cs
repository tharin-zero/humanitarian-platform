using Domain.Entities;

namespace Application.Interfaces;

public interface IShelterRepository
{
    Task<List<Shelter>> GetOpenAsync();
    Task UpdateAsync(Shelter shelter);
}
