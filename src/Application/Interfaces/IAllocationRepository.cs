using Domain.Entities;

namespace Application.Interfaces;

public interface IAllocationRepository
{
    Task AddAsync(Allocation allocation);
    Task<List<Allocation>> GetByRequestAsync(Guid requestId);
}
