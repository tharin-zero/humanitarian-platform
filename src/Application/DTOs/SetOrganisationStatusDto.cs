using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Application.DTOs;

public record SetOrganisationStatusDto(
    [property: EnumDataType(typeof(OrganisationStatus))]
    OrganisationStatus Status
);
