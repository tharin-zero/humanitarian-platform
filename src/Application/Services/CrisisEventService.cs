
using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;

namespace Application.Services;

public class CrisisEventService
{
    private readonly ICrisisEventRepository _crises;
    private readonly IUserRepository _users;
    private readonly IAuditRepository _audit;
    private readonly IUnitOfWork _unitOfWork;

    private static readonly HashSet<string> CrisisViewerRoles =
        new(StringComparer.OrdinalIgnoreCase)
        {
            "Citizen",
            "Volunteer",
            "Donor",
            "Coordinator",
            "Admin"
        };

    public CrisisEventService(
        ICrisisEventRepository crises,
        IUserRepository users,
        IAuditRepository audit,
        IUnitOfWork unitOfWork)
    {
        _crises = crises;
        _users = users;
        _audit = audit;
        _unitOfWork = unitOfWork;
    }

    public async Task<CrisisEventResponseDto> CreateAsync(
        CreateCrisisEventDto dto,
        Guid actorId)
    {
        await EnsureAdministratorAsync(actorId);

        ValidateCrisisDetails(
            dto.Name,
            dto.Description,
            dto.Type,
            dto.StartedAt);

        return await _unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            var crisis = new CrisisEvent
            {
                Id = Guid.NewGuid(),
                Name = dto.Name.Trim(),
                Description = dto.Description.Trim(),
                Type = dto.Type,
                IsActive = true,
                StartedAt = dto.StartedAt
            };

            await _crises.AddAsync(crisis);

            await _audit.AddAsync(new AuditEvent
            {
                Action = "CrisisEventCreated",
                EntityType = nameof(CrisisEvent),
                EntityId = crisis.Id,
                PerformedByUserId = actorId,
                Details = $"Created crisis '{crisis.Name}' of type {crisis.Type}."
            });

            return ToResponse(crisis);
        });
    }

    public async Task<List<CrisisEventResponseDto>> GetAllAsync(
        Guid actorId)
    {
        var user = await GetAuthorizedViewerAsync(actorId);

        var canViewAll =
            user.Role == UserRole.Admin ||
            user.Role == UserRole.Coordinator;

        var crises = await _crises.GetAllAsync(
            activeOnly: !canViewAll);

        return crises.Select(ToResponse).ToList();
    }

    public async Task<CrisisEventResponseDto?> GetByIdAsync(
        Guid crisisId,
        Guid actorId)
    {
        var user = await GetAuthorizedViewerAsync(actorId);

        var crisis = await _crises.GetByIdAsync(crisisId);

        if (crisis is null)
            return null;

        var canViewInactive =
            user.Role == UserRole.Admin ||
            user.Role == UserRole.Coordinator;

        if (!crisis.IsActive && !canViewInactive)
            return null;

        return ToResponse(crisis);
    }

    public async Task<CrisisEventResponseDto?> UpdateAsync(
        Guid crisisId,
        UpdateCrisisEventDto dto,
        Guid actorId)
    {
        await EnsureAdministratorAsync(actorId);

        ValidateCrisisDetails(
            dto.Name,
            dto.Description,
            dto.Type,
            dto.StartedAt);

        return await _unitOfWork.ExecuteInTransactionAsync<CrisisEventResponseDto?>(async () =>
        {
            var crisis = await _crises.GetByIdAsync(crisisId);

            if (crisis is null)
                return null;

            crisis.Name = dto.Name.Trim();
            crisis.Description = dto.Description.Trim();
            crisis.Type = dto.Type;
            crisis.StartedAt = dto.StartedAt;

            await _crises.UpdateAsync(crisis);

            await _audit.AddAsync(new AuditEvent
            {
                Action = "CrisisEventUpdated",
                EntityType = nameof(CrisisEvent),
                EntityId = crisis.Id,
                PerformedByUserId = actorId,
                Details = $"Updated crisis '{crisis.Name}'."
            });

            return ToResponse(crisis);
        });
    }

    public async Task<CrisisEventResponseDto?> SetActivationAsync(
        Guid crisisId,
        bool isActive,
        Guid actorId)
    {
        await EnsureAdministratorAsync(actorId);

        return await _unitOfWork.ExecuteInTransactionAsync<CrisisEventResponseDto?>(async () =>
        {
            var crisis = await _crises.GetByIdAsync(crisisId);

            if (crisis is null)
                return null;

            if (crisis.IsActive == isActive)
                return ToResponse(crisis);

            crisis.IsActive = isActive;

            await _crises.UpdateAsync(crisis);

            await _audit.AddAsync(new AuditEvent
            {
                Action = isActive
                    ? "CrisisEventActivated"
                    : "CrisisEventDeactivated",
                EntityType = nameof(CrisisEvent),
                EntityId = crisis.Id,
                PerformedByUserId = actorId,
                Details = $"Crisis '{crisis.Name}' was " +
                          (isActive ? "activated." : "deactivated.")
            });

            return ToResponse(crisis);
        });
    }

    private async Task<User> GetActiveUserAsync(Guid userId)
    {
        var user = await _users.GetByIdAsync(userId);

        if (user is null || !user.IsActive)
        {
            throw new UnauthorizedAccessException(
                "An active authenticated account is required.");
        }

        return user;
    }

    private async Task<User> GetAuthorizedViewerAsync(Guid userId)
    {
        var user = await GetActiveUserAsync(userId);

        var roleName = user.Role.ToString();

        if (!CrisisViewerRoles.Contains(roleName))
        {
            throw new UnauthorizedAccessException(
                "Your account does not have permission to view crisis events.");
        }

        return user;
    }

    private async Task EnsureAdministratorAsync(Guid userId)
    {
        var user = await GetActiveUserAsync(userId);

        if (user.Role != UserRole.Admin)
        {
            throw new UnauthorizedAccessException(
                "Only Administrators can manage crisis events.");
        }
    }

    private static void ValidateCrisisDetails(
        string name,
        string description,
        CrisisType type,
        DateTime startedAt)
    {
        if (string.IsNullOrWhiteSpace(name) ||
            name.Trim().Length < 3 ||
            name.Trim().Length > 150)
        {
            throw new ArgumentException(
                "The crisis name must contain between 3 and 150 characters.");
        }

        if (string.IsNullOrWhiteSpace(description) ||
            description.Trim().Length < 10 ||
            description.Trim().Length > 2000)
        {
            throw new ArgumentException(
                "The crisis description must contain between 10 and 2000 characters.");
        }

        if (!Enum.IsDefined(type))
        {
            throw new ArgumentException(
                "The selected crisis type is invalid.");
        }

        if (startedAt == default)
        {
            throw new ArgumentException(
                "A valid crisis start date is required.");
        }
    }

    private static CrisisEventResponseDto ToResponse(
        CrisisEvent crisis)
    {
        return new CrisisEventResponseDto(
            crisis.Id,
            crisis.Name,
            crisis.Description,
            crisis.Type,
            crisis.IsActive,
            crisis.StartedAt);
    }
}
