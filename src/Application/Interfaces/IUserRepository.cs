
using Domain.Entities;
using Domain.Enums;

namespace Application.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(Guid id);
    Task<User?> GetByEmailAsync(string email);
    Task AddAsync(User user);
    Task UpdateAsync(User user);

    Task<User?> ChangeRoleSafelyAsync(Guid targetUserId, UserRole newRole);
}
