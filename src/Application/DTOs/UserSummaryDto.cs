using Domain.Entities;

namespace Application.DTOs;

public record UserSummaryDto(
    Guid Id,
    string FullName,
    string Email,
    string Role,
    bool IsActive,
    DateTime CreatedAt)
{
    public static UserSummaryDto From(User user) => new(
        user.Id,
        user.FullName,
        user.Email,
        user.Role.ToString(),
        user.IsActive,
        user.CreatedAt);
}
