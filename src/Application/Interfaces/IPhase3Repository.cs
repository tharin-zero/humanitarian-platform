using Domain.Entities;

namespace Application.Interfaces;

public interface IPhase3Repository
{
    Task<List<Shelter>> GetSheltersAsync(bool includeUnavailable);
    Task<Shelter?> GetShelterAsync(Guid id);
    Task AddShelterAsync(Shelter shelter);
    Task SaveShelterAsync(Shelter shelter);
    Task<bool> TryUpdateShelterAsync(Shelter shelter);
    Task DeleteShelterAsync(Shelter shelter);
    Task<List<Resource>> GetResourcesAsync(Domain.Enums.ResourceCategory? category, bool lowStockOnly);
    Task<Resource?> GetResourceAsync(Guid id);
    Task AddResourceAsync(Resource resource);
    Task SaveResourceAsync(Resource resource);
    Task DeleteResourceAsync(Resource resource);
    Task<bool> TryAddStockAsync(Guid resourceId, int quantity);
    Task<bool> TryDispatchAsync(Guid resourceId, int quantity);
    Task AddMovementAsync(ResourceMovement movement);
    Task<List<ResourceMovement>> GetMovementsAsync(Guid resourceId);
}
