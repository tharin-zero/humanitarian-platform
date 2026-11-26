using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;

namespace Application.Services;

public class AllocationService
{
    // Only approved requests can receive shelter or aid
    private static readonly RequestStatus[] AllocatableStatuses = { RequestStatus.Approved, RequestStatus.InProgress };

    private readonly IAssistanceRequestRepository _requests;
    private readonly IShelterRepository _shelters;
    private readonly IResourceRepository _resources;
    private readonly IAllocationRepository _allocations;
    private readonly IAuditRepository _audit;
    private readonly IAllocationStrategy _strategy;

    public AllocationService(
        IAssistanceRequestRepository requests,
        IShelterRepository shelters,
        IResourceRepository resources,
        IAllocationRepository allocations,
        IAuditRepository audit,
        IAllocationStrategy strategy)
    {
        _requests = requests;
        _shelters = shelters;
        _resources = resources;
        _allocations = allocations;
        _audit = audit;
        _strategy = strategy;
    }

    // Places the request's people in the best open shelter.
    // Returns null if the request doesn't exist. Throws InvalidOperationException on a conflict.
    public async Task<Allocation?> AllocateShelterAsync(Guid requestId, Guid actorId)
    {
        var request = await LoadAllocatableAsync(requestId);
        if (request is null)
            return null;

        var existing = await _allocations.GetByRequestAsync(requestId);
        if (existing.Any(a => a.ShelterId is not null))
            throw new InvalidOperationException("This request already has a shelter allocation.");

        var shelter = _strategy.PickShelter(request, await _shelters.GetOpenAsync());
        if (shelter is null)
            throw new InvalidOperationException("No open shelter has space for this request.");

        shelter.Admit(request.PeopleAffected);
        await _shelters.UpdateAsync(shelter);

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
    }

    // Reserves aid of the request's category from the best stocked resource.
    // Returns null if the request doesn't exist. Throws InvalidOperationException on a conflict.
    public async Task<Allocation?> AllocateResourceAsync(Guid requestId, Guid actorId)
    {
        var request = await LoadAllocatableAsync(requestId);
        if (request is null)
            return null;

        var existing = await _allocations.GetByRequestAsync(requestId);
        if (existing.Any(a => a.ResourceId is not null))
            throw new InvalidOperationException("This request already has a resource allocation.");

        var resource = _strategy.PickResource(request, await _resources.GetByCategoryAsync(request.AidNeeded));
        if (resource is null)
            throw new InvalidOperationException($"No {request.AidNeeded} resource has enough stock for this request.");

        resource.Allocate(request.PeopleAffected);
        await _resources.UpdateAsync(resource);

        var allocation = new Allocation
        {
            Id = Guid.NewGuid(),
            AssistanceRequestId = request.Id,
            ResourceId = resource.Id,
            Quantity = request.PeopleAffected,
            AllocatedByUserId = actorId,
            AllocatedAt = DateTime.UtcNow
        };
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
    }

    public Task<List<Allocation>> GetForRequestAsync(Guid requestId)
    {
        return _allocations.GetByRequestAsync(requestId);
    }

    private async Task<AssistanceRequest?> LoadAllocatableAsync(Guid requestId)
    {
        var request = await _requests.GetByIdAsync(requestId);
        if (request is null)
            return null;

        if (!AllocatableStatuses.Contains(request.Status))
            throw new InvalidOperationException($"Allocation needs an approved request. This one is {request.Status}.");

        return request;
    }
}
