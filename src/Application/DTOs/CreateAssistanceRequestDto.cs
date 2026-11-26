using Domain.Enums;

namespace Application.DTOs;

public record CreateAssistanceRequestDto(
    string Title,
    string Descrioption,
    ResourceCategory AidNeeded,
    int PeopleAffected,
    double Latitude,
    double Longitude,
    Guid CrisisEventID);
