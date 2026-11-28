namespace Application.DTOs;

public record RegisterDto(string FullName, string Email, string Password);

public record LoginDto(string Email, string Password);

public record AuthResponseDto(
    string Token,
    DateTime ExpiresAtUtc,
    Guid UserId,
    string FullName,
    string Role);
