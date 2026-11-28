
using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Application.DTOs;

public record CreateCrisisEventDto(
    [property: Required]
    [property: StringLength(150, MinimumLength = 3)]
    string Name,

    [property: Required]
    [property: StringLength(2000, MinimumLength = 10)]
    string Description,

    [property: EnumDataType(typeof(CrisisType))]
    CrisisType Type,

    DateTime StartedAt
);
