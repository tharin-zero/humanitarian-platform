
using Domain.Entities;

namespace Application.Interfaces;

public interface ICrisisEventRepository
{
    Task AddAsync(CrisisEvent crisisEvent);

    Task<CrisisEvent?> GetByIdAsync(Guid id);

    Task<List<CrisisEvent>> GetAllAsync(bool activeOnly);

    Task UpdateAsync(CrisisEvent crisisEvent);
}
