using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Application.DTOs;

public record CreateOrganisationDto(
    [property: Required]
    [property: StringLength(150, MinimumLength = 2)]
    string Name,
    [property: Required]
    [property: StringLength(2000, MinimumLength = 10)]
    string Description,
    [property: EnumDataType(typeof(OrganisationType))]
    OrganisationType Type,
    [property: StringLength(100)]
    string? RegistrationNumber,
    [property: Required]
    [property: EmailAddress]
    [property: StringLength(256)]
    string ContactEmail,
    [property: StringLength(30)]
    string? ContactPhone,
    [property: Required]
    [property: StringLength(500, MinimumLength = 5)]
    string Address
);
