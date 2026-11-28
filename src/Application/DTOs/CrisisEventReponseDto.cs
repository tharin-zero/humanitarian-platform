
using Domain.Enums;

namespace Application.DTOs;

public record CrisisEventResponseDto(
    Guid Id,
    string Name,
    string Description,
    CrisisType Type,
    bool IsActive,
    DateTime StartedAt
);
