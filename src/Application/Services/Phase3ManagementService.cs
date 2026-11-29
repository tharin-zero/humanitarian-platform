using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;

namespace Application.Services;

public sealed class Phase3ManagementService
{
    private readonly IPhase3Repository _repository;
    private readonly IUserRepository _users;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuditRepository _audit;

    public Phase3ManagementService(IPhase3Repository repository, IUserRepository users,
        IUnitOfWork unitOfWork, IAuditRepository audit)
    {
        _repository = repository;
        _users = users;
        _unitOfWork = unitOfWork;
        _audit = audit;
    }

    private async Task EnsureStaffAsync(Guid actorId)
    {
        var user = await _users.GetByIdAsync(actorId);
        if (user is null || !user.IsActive ||
            (user.Role != UserRole.Admin && user.Role != UserRole.Coordinator))
            throw new UnauthorizedAccessException("Active Coordinators or Administrators only.");
    }

    private async Task EnsureAdminAsync(Guid actorId)
    {
        var user = await _users.GetByIdAsync(actorId);
        if (user is null || !user.IsActive || user.Role != UserRole.Admin)
            throw new UnauthorizedAccessException("Active Administrators only.");
    }

    public async Task<List<ShelterResponseDto>> GetSheltersAsync(bool all)
    {
        var items = await _repository.GetSheltersAsync(all);
        return items.Select(ToDto).ToList();
    }

    public async Task<ShelterResponseDto?> GetShelterAsync(Guid id)
    {
        var item = await _repository.GetShelterAsync(id);
        return item is null ? null : ToDto(item);
    }

    public async Task<ShelterResponseDto> CreateShelterAsync(CreateShelterDto dto, Guid actor)
    {
        await EnsureStaffAsync(actor);
        ValidateFacilities(dto.Facilities);
        var shelter = new Shelter
        {
            Id = Guid.NewGuid(), Name = dto.Name.Trim(), Address = dto.Address.Trim(),
            Latitude = dto.Latitude, Longitude = dto.Longitude, Capacity = dto.Capacity,
            Availability = dto.Availability, WheelchairAccessible = dto.WheelchairAccessible,
            Facilities = dto.Facilities.Select(x => new ShelterFacility { Name = x.Trim() }).ToList()
        };
        await _unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            await _repository.AddShelterAsync(shelter);
            await Audit(actor, "ShelterCreated", shelter.Id, shelter.Name);
            return true;
        });
        return ToDto(shelter);
    }

    public async Task<ShelterResponseDto?> UpdateShelterAsync(Guid id, UpdateShelterDto dto, Guid actor)
    {
        await EnsureStaffAsync(actor);
        ValidateFacilities(dto.Facilities);
        var shelter = await _repository.GetShelterAsync(id);
        if (shelter is null) return null;
        if (dto.Capacity < 1)
            throw new ArgumentOutOfRangeException(nameof(dto.Capacity), "Capacity must be at least one.");

        shelter.Name = dto.Name.Trim(); shelter.Address = dto.Address.Trim();
        shelter.Latitude = dto.Latitude; shelter.Longitude = dto.Longitude;
        shelter.Capacity = dto.Capacity; shelter.Availability = dto.Availability;
        shelter.WheelchairAccessible = dto.WheelchairAccessible;
        shelter.Facilities = dto.Facilities.Select(x => new ShelterFacility { ShelterId = id, Name = x.Trim() }).ToList();

        await _unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            var saved = await _repository.TryUpdateShelterAsync(shelter);
            if (!saved)
                throw new InvalidOperationException(
                    "Capacity cannot be lower than the shelter's current occupancy. The shelter may also have changed; reload and retry.");

            await Audit(actor, "ShelterUpdated", id, shelter.Name);
            return true;
        });

        var refreshed = await _repository.GetShelterAsync(id);
        return refreshed is null ? null : ToDto(refreshed);
    }

    public async Task<bool> DeleteShelterAsync(Guid id, Guid actor)
    {
        await EnsureAdminAsync(actor);
        var shelter = await _repository.GetShelterAsync(id);
        if (shelter is null) return false;
        if (shelter.CurrentOccupancy > 0)
            throw new InvalidOperationException("A shelter with occupants cannot be deleted.");
        await _unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            await _repository.DeleteShelterAsync(shelter);
            await Audit(actor, "ShelterDeleted", id, shelter.Name);
            return true;
        });
        return true;
    }

    public async Task<List<ResourceResponseDto>> GetResourcesAsync(ResourceCategory? category, bool lowStockOnly)
        => (await _repository.GetResourcesAsync(category, lowStockOnly)).Select(ToDto).ToList();

    public async Task<ResourceResponseDto?> GetResourceAsync(Guid id)
    {
        var item = await _repository.GetResourceAsync(id);
        return item is null ? null : ToDto(item);
    }

    public async Task<ResourceResponseDto> CreateResourceAsync(CreateResourceDto dto, Guid actor)
    {
        await EnsureStaffAsync(actor);
        var resource = new Resource
        {
            Id = Guid.NewGuid(), Name = dto.Name.Trim(), Category = dto.Category, Unit = dto.Unit.Trim(),
            Latitude = dto.Latitude, Longitude = dto.Longitude, StorageLocation = dto.StorageLocation.Trim(),
            ReorderLevel = dto.ReorderLevel
        };
        if (dto.OpeningQuantity > 0) resource.AddStock(dto.OpeningQuantity);
        await _unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            await _repository.AddResourceAsync(resource);
            if (dto.OpeningQuantity > 0)
                await _repository.AddMovementAsync(Movement(resource.Id, ResourceMovementType.Replenishment,
                    dto.OpeningQuantity, "Opening stock", actor, null));
            await Audit(actor, "ResourceCreated", resource.Id, resource.Name);
            return true;
        });
        return ToDto(resource);
    }

    public async Task<ResourceResponseDto?> UpdateResourceAsync(Guid id, UpdateResourceDto dto, Guid actor)
    {
        await EnsureStaffAsync(actor);
        var resource = await _repository.GetResourceAsync(id);
        if (resource is null) return null;
        resource.Name = dto.Name.Trim(); resource.Category = dto.Category; resource.Unit = dto.Unit.Trim();
        resource.Latitude = dto.Latitude; resource.Longitude = dto.Longitude;
        resource.StorageLocation = dto.StorageLocation.Trim(); resource.ReorderLevel = dto.ReorderLevel;
        await _unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            await _repository.SaveResourceAsync(resource);
            await Audit(actor, "ResourceUpdated", id, resource.Name);
            return true;
        });
        return ToDto(resource);
    }

    public async Task<bool> DeleteResourceAsync(Guid id, Guid actor)
    {
        await EnsureAdminAsync(actor);
        var resource = await _repository.GetResourceAsync(id);
        if (resource is null) return false;
        if (resource.QuantityAvailable > 0)
            throw new InvalidOperationException("A resource with remaining stock cannot be deleted. Adjust or dispatch stock first.");
        if ((await _repository.GetMovementsAsync(id)).Count > 0)
            throw new InvalidOperationException("A resource with movement history cannot be deleted. Keep the inventory audit trail.");
        await _unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            await _repository.DeleteResourceAsync(resource);
            await Audit(actor, "ResourceDeleted", id, resource.Name);
            return true;
        });
        return true;
    }

    public Task<ResourceResponseDto?> AdjustStockAsync(
        Guid id, ResourceStockOperationDto dto, Guid actor)
        => AddStockAsync(id, dto, actor, ResourceMovementType.Adjustment,
            "ResourceStockAdjusted");

    public Task<ResourceResponseDto?> ReplenishAsync(
        Guid id, ResourceStockOperationDto dto, Guid actor)
        => AddStockAsync(id, dto, actor, ResourceMovementType.Replenishment,
            "ResourceReplenished");

    private async Task<ResourceResponseDto?> AddStockAsync(
        Guid id,
        ResourceStockOperationDto dto,
        Guid actor,
        ResourceMovementType movementType,
        string auditAction)
    {
        await EnsureStaffAsync(actor);

        if (dto.Quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero.");

        var resource = await _repository.GetResourceAsync(id);
        if (resource is null) return null;

        await _unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            var updated = await _repository.TryAddStockAsync(id, dto.Quantity);
            if (!updated)
                throw new InvalidOperationException(
                    "Stock could not be increased. The resource may no longer exist or the quantity would exceed the supported limit.");

            await _repository.AddMovementAsync(
                Movement(id, movementType, dto.Quantity, dto.Reason, actor, null));

            await Audit(actor, auditAction, id, $"+{dto.Quantity}: {dto.Reason}");
            return true;
        });

        // ExecuteUpdate bypasses EF's change tracker, so retrieve a fresh value.
        resource = await _repository.GetResourceAsync(id);
        return resource is null ? null : ToDto(resource);
    }

    public async Task<ResourceResponseDto?> DispatchAsync(Guid id, DispatchResourceDto dto, Guid actor)
    {
        await EnsureStaffAsync(actor);
        var resource = await _repository.GetResourceAsync(id);
        if (resource is null) return null;
        await _unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            var allocated = await TryDispatchAtomicAsync(id, dto.Quantity);
            if (!allocated) throw new InvalidOperationException("Insufficient stock for this dispatch.");
            await _repository.AddMovementAsync(Movement(id, ResourceMovementType.Dispatch, dto.Quantity, dto.Reason, actor, dto.AssistanceRequestId));
            await Audit(actor, "ResourceDispatched", id, $"-{dto.Quantity}: {dto.Reason}");
            return true;
        });
        resource = await _repository.GetResourceAsync(id);
        return resource is null ? null : ToDto(resource);
    }

    public Task<List<ResourceMovement>> GetMovementsAsync(Guid id) => _repository.GetMovementsAsync(id);

    private async Task<bool> TryDispatchAtomicAsync(Guid id, int quantity)
    {
        // The repository applies this conditional decrement as one SQL statement.
        return await _repository.TryDispatchAsync(id, quantity);
    }

    private Task Audit(Guid actor, string action, Guid id, string details)
        => _audit.AddAsync(new AuditEvent { Action = action, EntityType = "ShelterOrResource", EntityId = id, PerformedByUserId = actor, Details = details });

    private static void ValidateFacilities(List<string> facilities)
    {
        if (facilities.Count > 50 || facilities.Any(x => string.IsNullOrWhiteSpace(x) || x.Length > 80))
            throw new ArgumentException("Provide at most 50 non-empty facility names, each no longer than 80 characters.");
    }

    private static ResourceMovement Movement(Guid resourceId, ResourceMovementType type, int quantity, string reason, Guid actor, Guid? requestId)
        => new() { ResourceId = resourceId, Type = type, Quantity = quantity, Reason = reason.Trim(), PerformedByUserId = actor, AssistanceRequestId = requestId };

    private static ShelterResponseDto ToDto(Shelter s) => new()
    {
        Id = s.Id, Name = s.Name, Address = s.Address, Latitude = s.Latitude, Longitude = s.Longitude,
        Capacity = s.Capacity, CurrentOccupancy = s.CurrentOccupancy, AvailableSpaces = s.AvailableSpaces,
        Availability = s.Availability, WheelchairAccessible = s.WheelchairAccessible,
        Facilities = s.Facilities.Select(f => f.Name).ToList()
    };

    private static ResourceResponseDto ToDto(Resource r) => new()
    {
        Id = r.Id, Name = r.Name, Category = r.Category, Unit = r.Unit, QuantityAvailable = r.QuantityAvailable,
        Latitude = r.Latitude, Longitude = r.Longitude, StorageLocation = r.StorageLocation,
        ReorderLevel = r.ReorderLevel, IsLowStock = r.QuantityAvailable <= r.ReorderLevel
    };
}
