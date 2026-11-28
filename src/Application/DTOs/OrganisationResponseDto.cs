using Domain.Enums;

namespace Application.DTOs;

public record OrganisationResponseDto(
    Guid Id,
    string Name,
    string Description,
    OrganisationType Type,
    string? RegistrationNumber,
    string ContactEmail,
    string? ContactPhone,
    string Address,
    Guid CreatedByUserId,
    OrganisationStatus Status,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);
