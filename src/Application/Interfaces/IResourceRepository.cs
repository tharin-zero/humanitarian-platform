using Domain.Entities;
using Domain.Enums;

namespace Application.Interfaces;

public interface IResourceRepository
{
    Task<List<Resource>> GetByCategoryAsync(ResourceCategory category);
    Task<Resource?> GetByIdAsync(Guid id);
    Task UpdateAsync(Resource resource);
    Task<bool>TryAllocateAsync(Guid resourceId, int quantity);
    Task AddMovementAsync(ResourceMovement movement);
}
