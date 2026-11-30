
using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;

namespace Application.Services;

public class AllocationService
{
    private static readonly RequestStatus[] AllocatableStatuses =
    {
        RequestStatus.Approved,
        RequestStatus.InProgress
    };

    private readonly IAssistanceRequestRepository _requests;
    private readonly IShelterRepository _shelters;
    private readonly IResourceRepository _resources;
    private readonly IAllocationRepository _allocations;
    private readonly IAuditRepository _audit;
    private readonly IAllocationStrategy _strategy;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUserRepository _users;

    public AllocationService(
        IAssistanceRequestRepository requests,
        IShelterRepository shelters,
        IResourceRepository resources,
        IAllocationRepository allocations,
        IAuditRepository audit,
        IAllocationStrategy strategy,
        IUnitOfWork unitOfWork,
        IUserRepository users)
    {
        _requests = requests;
        _shelters = shelters;
        _resources = resources;
        _allocations = allocations;
        _audit = audit;
        _strategy = strategy;
        _unitOfWork = unitOfWork;
        _users = users;
    }

    private async Task EnsureAuthorizedStaffAsync(Guid userId)
    {
        var user = await _users.GetByIdAsync(userId);

        if (user is null ||
            !user.IsActive ||
            (user.Role != UserRole.Coordinator &&
             user.Role != UserRole.Admin))
        {
            throw new UnauthorizedAccessException(
                "Only active Coordinators and Administrators can perform allocations.");
        }
    }

    public async Task<Allocation?> AllocateShelterAsync(
        Guid requestId,
        Guid actorId,
        Guid? shelterId = null,
        int? quantity = null)
    {
        await EnsureAuthorizedStaffAsync(actorId);

        return await _unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            var request = await LoadAllocatableAsync(requestId);

            if (request is null)
                return null;

            var existing = await _allocations.GetByRequestAsync(requestId);

            if (shelterId.HasValue || quantity.HasValue)
            {
                if (!quantity.HasValue || quantity.Value <= 0)
                    throw new ArgumentException("Quantity must be greater than zero.");

                if (!shelterId.HasValue || shelterId.Value == Guid.Empty)
                    throw new ArgumentException("Select a shelter.");

                var selected = await _shelters.GetByIdAsync(shelterId.Value);

                if (selected is null || !selected.IsOpen ||
                    selected.Availability != ShelterAvailability.Available)
                {
                    throw new InvalidOperationException(
                        "The selected shelter is not open and available.");
                }

                var admitted = await _shelters.TryAdmitAsync(selected.Id, quantity.Value);

                if (!admitted)
                {
                    throw new InvalidOperationException(
                        $"Only {Math.Max(0, selected.AvailableSpaces)} spaces remain at {selected.Name} (requested {quantity.Value}).");
                }

                if (existing.Any(a => a.ShelterId is not null))
                    throw new InvalidOperationException(
                        "This request already has a shelter allocation.");

                var manualAllocation = new Allocation
                {
                    Id = Guid.NewGuid(),
                    AssistanceRequestId = request.Id,
                    ShelterId = selected.Id,
                    Quantity = quantity.Value,
                    AllocatedByUserId = actorId,
                    AllocatedAt = DateTime.UtcNow
                };

                await _allocations.AddAsync(manualAllocation);

                await _audit.AddAsync(new AuditEvent
                {
                    Action = "ShelterAllocated",
                    EntityType = nameof(Allocation),
                    EntityId = manualAllocation.Id,
                    PerformedByUserId = actorId,
                    Details = $"Allocated {quantity.Value} people to shelter {selected.Name} for request {request.Id}."
                });

                return manualAllocation;
            }

            if (existing.Any(a => a.ShelterId is not null))
                throw new InvalidOperationException(
                    "This request already has a shelter allocation.");

            var shelter = _strategy.PickShelter(
                request,
                await _shelters.GetOpenAsync());

            if (shelter is null)
                throw new InvalidOperationException(
                    "No open shelter has space for this request.");

            var autoAdmitted = await _shelters.TryAdmitAsync(
                shelter.Id,
                request.PeopleAffected);

            if (!autoAdmitted)
                throw new InvalidOperationException(
                    "The selected shelter no longer has enough available space. Please retry.");

            var allocation = new Allocation
            {
                Id = Guid.NewGuid(),
                AssistanceRequestId = request.Id,
                ShelterId = shelter.Id,
                Quantity = request.PeopleAffected,
                AllocatedByUserId = actorId,
                AllocatedAt = DateTime.UtcNow
            };

            await _allocations.AddAsync(allocation);

            await _audit.AddAsync(new AuditEvent
            {
                Action = "ShelterAllocated",
                EntityType = nameof(Allocation),
                EntityId = allocation.Id,
                PerformedByUserId = actorId,
                Details = $"Allocated {request.PeopleAffected} people to shelter {shelter.Name} for request {request.Id}."
            });

            return allocation;
        });
    }

    public async Task<Allocation?> AllocateResourceAsync(
        Guid requestId,
        Guid actorId,
        Guid? resourceId = null,
        int? quantity = null)
    {
        await EnsureAuthorizedStaffAsync(actorId);

        return await _unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            var request = await LoadAllocatableAsync(requestId);

            if (request is null)
                return null;

            var existing = await _allocations.GetByRequestAsync(requestId);

            if (resourceId.HasValue || quantity.HasValue)
            {
                if (!quantity.HasValue || quantity.Value <= 0)
                    throw new ArgumentException("Quantity must be greater than zero.");

                if (!resourceId.HasValue || resourceId.Value == Guid.Empty)
                    throw new ArgumentException("Select a resource.");

                var selected = await _resources.GetByIdAsync(resourceId.Value);

                if (selected is null)
                    throw new InvalidOperationException("The selected resource does not exist.");

                if (selected.Category != request.AidNeeded)
                {
                    throw new InvalidOperationException(
                        $"Resource {selected.Name} provides {selected.Category}, but this request needs {request.AidNeeded}.");
                }

                var allocated = await _resources.TryAllocateAsync(selected.Id, quantity.Value);

                if (!allocated)
                {
                    throw new InvalidOperationException(
                        $"Only {Math.Max(0, selected.QuantityAvailable)} units of {selected.Name} remain (requested {quantity.Value}).");
                }

                if (existing.Any(a => a.ResourceId is not null))
                    throw new InvalidOperationException(
                        "This request already has a resource allocation.");

                var manualAllocation = new Allocation
                {
                    Id = Guid.NewGuid(),
                    AssistanceRequestId = request.Id,
                    ResourceId = selected.Id,
                    Quantity = quantity.Value,
                    AllocatedByUserId = actorId,
                    AllocatedAt = DateTime.UtcNow
                };

                await _resources.AddMovementAsync(new ResourceMovement
                {
                    ResourceId = selected.Id,
                    Type = ResourceMovementType.Allocation,
                    Quantity = quantity.Value,
                    Reason = $"Allocated to assistance request {request.Id}.",
                    PerformedByUserId = actorId,
                    AssistanceRequestId = request.Id
                });

                await _allocations.AddAsync(manualAllocation);

                await _audit.AddAsync(new AuditEvent
                {
                    Action = "ResourceAllocated",
                    EntityType = nameof(Allocation),
                    EntityId = manualAllocation.Id,
                    PerformedByUserId = actorId,
                    Details = $"Allocated {quantity.Value} units of {selected.Name} ({request.AidNeeded}) for request {request.Id}."
                });

                return manualAllocation;
            }

            if (existing.Any(a => a.ResourceId is not null))
                throw new InvalidOperationException(
                    "This request already has a resource allocation.");

            var resource = _strategy.PickResource(
                request,
                await _resources.GetByCategoryAsync(request.AidNeeded));

            if (resource is null)
                throw new InvalidOperationException(
                    $"No {request.AidNeeded} resource has enough stock for this request.");

            var autoAllocated = await _resources.TryAllocateAsync(
                resource.Id,
                request.PeopleAffected);

            if (!autoAllocated)
                throw new InvalidOperationException(
                    "The selected resource no longer has enough stock. Please retry.");

            var allocation = new Allocation
            {
                Id = Guid.NewGuid(),
                AssistanceRequestId = request.Id,
                ResourceId = resource.Id,
                Quantity = request.PeopleAffected,
                AllocatedByUserId = actorId,
                AllocatedAt = DateTime.UtcNow
            };

            await _resources.AddMovementAsync(new ResourceMovement
            {
                ResourceId = resource.Id,
                Type = ResourceMovementType.Allocation,
                Quantity = request.PeopleAffected,
                Reason = $"Allocated to assistance request {request.Id}.",
                PerformedByUserId = actorId,
                AssistanceRequestId = request.Id
            });

            await _allocations.AddAsync(allocation);

            await _audit.AddAsync(new AuditEvent
            {
                Action = "ResourceAllocated",
                EntityType = nameof(Allocation),
                EntityId = allocation.Id,
                PerformedByUserId = actorId,
                Details = $"Allocated {request.PeopleAffected} units of {request.AidNeeded} from {resource.Name} for request {request.Id}."
            });

            return allocation;
        });
    }

    public Task<List<Allocation>> GetForRequestAsync(Guid requestId)
    {
        return _allocations.GetByRequestAsync(requestId);
    }

    private async Task<AssistanceRequest?> LoadAllocatableAsync(
        Guid requestId)
    {
        var request = await _requests.GetByIdAsync(requestId);

        if (request is null)
            return null;

        if (!AllocatableStatuses.Contains(request.Status))
            throw new InvalidOperationException(
                $"Allocation needs an approved request. This one is {request.Status}.");

        return request;
    }
}
