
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
        Guid actorId)
    {
        await EnsureAuthorizedStaffAsync(actorId);

        return await _unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            var request = await LoadAllocatableAsync(requestId);

            if (request is null)
                return null;

            var existing = await _allocations.GetByRequestAsync(requestId);

            if (existing.Any(a => a.ShelterId is not null))
                throw new InvalidOperationException(
                    "This request already has a shelter allocation.");

            var shelter = _strategy.PickShelter(
                request,
                await _shelters.GetOpenAsync());

            if (shelter is null)
                throw new InvalidOperationException(
                    "No open shelter has space for this request.");

            var admitted = await _shelters.TryAdmitAsync(
                shelter.Id,
                request.PeopleAffected);

            if (!admitted)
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
        Guid actorId)
    {
        await EnsureAuthorizedStaffAsync(actorId);

        return await _unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            var request = await LoadAllocatableAsync(requestId);

            if (request is null)
                return null;

            var existing = await _allocations.GetByRequestAsync(requestId);

            if (existing.Any(a => a.ResourceId is not null))
                throw new InvalidOperationException(
                    "This request already has a resource allocation.");

            var resource = _strategy.PickResource(
                request,
                await _resources.GetByCategoryAsync(request.AidNeeded));

            if (resource is null)
                throw new InvalidOperationException(
                    $"No {request.AidNeeded} resource has enough stock for this request.");

            var allocated = await _resources.TryAllocateAsync(
                resource.Id,
                request.PeopleAffected);

            if (!allocated)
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
