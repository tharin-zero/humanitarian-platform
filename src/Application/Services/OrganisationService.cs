using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;

namespace Application.Services;

public class OrganisationService
{
    private readonly IOrganisationRepository _organisations;
    private readonly IUserRepository _users;
    private readonly IAuditRepository _audit;
    private readonly IUnitOfWork _unitOfWork;

    public OrganisationService(
        IOrganisationRepository organisations,
        IUserRepository users,
        IAuditRepository audit,
        IUnitOfWork unitOfWork)
    {
        _organisations = organisations;
        _users = users;
        _audit = audit;
        _unitOfWork = unitOfWork;
    }

    public async Task<OrganisationResponseDto> RegisterAsync(
        CreateOrganisationDto dto,
        Guid actorId)
    {
        var user = await GetActiveUserAsync(actorId);
        ValidateDetails(dto.Name, dto.Description, dto.Type, dto.ContactEmail, dto.Address);

        var registrationNumber = NormalizeOptional(dto.RegistrationNumber);
        await EnsureRegistrationNumberAvailableAsync(registrationNumber);

        return await _unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            var organisation = new Organisation
            {
                Id = Guid.NewGuid(),
                Name = dto.Name.Trim(),
                Description = dto.Description.Trim(),
                Type = dto.Type,
                RegistrationNumber = registrationNumber,
                ContactEmail = dto.ContactEmail.Trim(),
                ContactPhone = NormalizeOptional(dto.ContactPhone),
                Address = dto.Address.Trim(),
                CreatedByUserId = user.Id,
                Status = OrganisationStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };

            await _organisations.AddAsync(organisation);
            await _audit.AddAsync(new AuditEvent
            {
                Action = "OrganisationRegistered",
                EntityType = nameof(Organisation),
                EntityId = organisation.Id,
                PerformedByUserId = actorId,
                Details = $"Registered organisation '{organisation.Name}' for verification."
            });

            return ToResponse(organisation);
        });
    }

    public async Task<List<OrganisationResponseDto>> GetDirectoryAsync(Guid actorId)
    {
        await GetActiveUserAsync(actorId);
        var items = await _organisations.GetAllAsync(verifiedAndActiveOnly: true);
        return items.Select(ToResponse).ToList();
    }

    public async Task<List<OrganisationResponseDto>> GetAllForAdminAsync(Guid actorId)
    {
        await EnsureAdministratorAsync(actorId);
        var items = await _organisations.GetAllAsync(verifiedAndActiveOnly: false);
        return items.Select(ToResponse).ToList();
    }

    public async Task<OrganisationResponseDto?> GetByIdAsync(Guid id, Guid actorId)
    {
        await GetActiveUserAsync(actorId);
        var organisation = await _organisations.GetByIdAsync(id);

        if (organisation is null)
            return null;

        var user = await GetActiveUserAsync(actorId);
        var isAdmin = user.Role == UserRole.Admin;
        var isOwner = organisation.CreatedByUserId == actorId;

        if (organisation.Status != OrganisationStatus.Verified && !isAdmin && !isOwner)
            return null;

        if (organisation.Status == OrganisationStatus.Suspended && !isAdmin)
            return null;

        return ToResponse(organisation);
    }

    public async Task<OrganisationResponseDto?> UpdateAsync(
        Guid id,
        UpdateOrganisationDto dto,
        Guid actorId)
    {
        var user = await GetActiveUserAsync(actorId);
        ValidateDetails(dto.Name, dto.Description, dto.Type, dto.ContactEmail, dto.Address);

        return await _unitOfWork.ExecuteInTransactionAsync<OrganisationResponseDto?>(async () =>
        {
            var organisation = await _organisations.GetByIdAsync(id);
            if (organisation is null)
                return null;

            var isAdmin = user.Role == UserRole.Admin;
            var isOwner = organisation.CreatedByUserId == actorId;

            if (!isAdmin && !isOwner)
                throw new UnauthorizedAccessException("Only the organisation owner or an Administrator can update this organisation.");

            if (organisation.Status == OrganisationStatus.Suspended && !isAdmin)
                throw new UnauthorizedAccessException("A suspended organisation can only be managed by an Administrator.");

            var registrationNumber = NormalizeOptional(dto.RegistrationNumber);
            await EnsureRegistrationNumberAvailableAsync(registrationNumber, id);

            organisation.Name = dto.Name.Trim();
            organisation.Description = dto.Description.Trim();
            organisation.Type = dto.Type;
            organisation.RegistrationNumber = registrationNumber;
            organisation.ContactEmail = dto.ContactEmail.Trim();
            organisation.ContactPhone = NormalizeOptional(dto.ContactPhone);
            organisation.Address = dto.Address.Trim();
            organisation.UpdatedAt = DateTime.UtcNow;

            // Material changes require verification again.
            if (!isAdmin && organisation.Status == OrganisationStatus.Verified)
                organisation.Status = OrganisationStatus.Pending;

            await _organisations.UpdateAsync(organisation);
            await _audit.AddAsync(new AuditEvent
            {
                Action = "OrganisationUpdated",
                EntityType = nameof(Organisation),
                EntityId = organisation.Id,
                PerformedByUserId = actorId,
                Details = $"Updated organisation '{organisation.Name}'."
            });

            return ToResponse(organisation);
        });
    }

    public async Task<OrganisationResponseDto?> SetStatusAsync(
        Guid id,
        OrganisationStatus status,
        Guid actorId)
    {
        await EnsureAdministratorAsync(actorId);

        if (!Enum.IsDefined(status))
            throw new ArgumentException("The requested organisation status is invalid.");

        return await _unitOfWork.ExecuteInTransactionAsync<OrganisationResponseDto?>(async () =>
        {
            var organisation = await _organisations.GetByIdAsync(id);
            if (organisation is null)
                return null;

            if (organisation.Status == status)
                return ToResponse(organisation);

            var previousStatus = organisation.Status;
            organisation.Status = status;
            organisation.UpdatedAt = DateTime.UtcNow;

            await _organisations.UpdateAsync(organisation);
            await _audit.AddAsync(new AuditEvent
            {
                Action = "OrganisationStatusChanged",
                EntityType = nameof(Organisation),
                EntityId = organisation.Id,
                PerformedByUserId = actorId,
                Details = $"Changed organisation '{organisation.Name}' from {previousStatus} to {status}."
            });

            return ToResponse(organisation);
        });
    }

    private async Task<User> GetActiveUserAsync(Guid userId)
    {
        var user = await _users.GetByIdAsync(userId);
        if (user is null || !user.IsActive)
            throw new UnauthorizedAccessException("An active authenticated account is required.");

        return user;
    }

    private async Task EnsureAdministratorAsync(Guid userId)
    {
        var user = await GetActiveUserAsync(userId);
        if (user.Role != UserRole.Admin)
            throw new UnauthorizedAccessException("Only Administrators can perform this operation.");
    }

    private async Task EnsureRegistrationNumberAvailableAsync(string? registrationNumber, Guid? excludingId = null)
    {
        if (!string.IsNullOrWhiteSpace(registrationNumber) &&
            await _organisations.RegistrationNumberExistsAsync(registrationNumber, excludingId))
        {
            throw new ArgumentException("An organisation with this registration number already exists.");
        }
    }

    private static void ValidateDetails(
        string name,
        string description,
        OrganisationType type,
        string contactEmail,
        string address)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Trim().Length is < 2 or > 150)
            throw new ArgumentException("Organisation name must contain between 2 and 150 characters.");

        if (string.IsNullOrWhiteSpace(description) || description.Trim().Length is < 10 or > 2000)
            throw new ArgumentException("Organisation description must contain between 10 and 2000 characters.");

        if (!Enum.IsDefined(type))
            throw new ArgumentException("The selected organisation type is invalid.");

        if (string.IsNullOrWhiteSpace(contactEmail) || contactEmail.Length > 256 || !contactEmail.Contains('@'))
            throw new ArgumentException("A valid organisation contact email is required.");

        if (string.IsNullOrWhiteSpace(address) || address.Trim().Length is < 5 or > 500)
            throw new ArgumentException("Organisation address must contain between 5 and 500 characters.");
    }

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static OrganisationResponseDto ToResponse(Organisation organisation) =>
        new(
            organisation.Id,
            organisation.Name,
            organisation.Description,
            organisation.Type,
            organisation.RegistrationNumber,
            organisation.ContactEmail,
            organisation.ContactPhone,
            organisation.Address,
            organisation.CreatedByUserId,
            organisation.Status,
            organisation.CreatedAt,
            organisation.UpdatedAt);
}
