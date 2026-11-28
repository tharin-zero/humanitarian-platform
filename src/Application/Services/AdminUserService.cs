
using Application.DTOs;
using Application.Interfaces;
using Domain.Enums;

namespace Application.Services;

public class AdminUserService
{
    private readonly IUserRepository _users;

    public AdminUserService(IUserRepository users)
    {
        _users = users;
    }

    public async Task<UserSummaryDto?> ChangeRoleAsync(
        Guid targetUserId,
        Guid actorUserId,
        UserRole newRole)
    {
        if (targetUserId == actorUserId)
            throw new InvalidOperationException(
                "Administrators cannot change their own role.");

        if (!Enum.IsDefined(newRole))
            throw new ArgumentException(
                "The requested role is invalid.");

        // Admin accounts are provisioned out-of-band.
        if (newRole == UserRole.Admin)
            throw new ArgumentException(
                "Admin roles can only be provisioned through a controlled database operation.");

        var user = await _users.ChangeRoleSafelyAsync(
            targetUserId,
            newRole);

        return user is null
            ? null
            : UserSummaryDto.From(user);
    }
}
