namespace Application.DTOs;

public sealed record CitizenProfileDto(
    Guid Id,
    string FullName,
    string Email,
    string? PhoneNumber,
    string Role,
    DateTime CreatedAt);

public sealed record UpdateCitizenProfileDto(
    string FullName,
    string Email);
