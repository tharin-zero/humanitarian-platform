
using System.Data;
using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByIdAsync(Guid id)
    {
        return await _context.Users.FindAsync(id);
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task AddAsync(User user)
    {
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(User user)
    {
        _context.Users.Update(user);
        await _context.SaveChangesAsync();
    }

    public async Task<User?> ChangeRoleSafelyAsync(
        Guid targetUserId,
        UserRole newRole)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        try
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == targetUserId);

            if (user is null)
            {
                await transaction.CommitAsync();
                return null;
            }

            bool isDemotingActiveAdmin =
                user.IsActive &&
                user.Role == UserRole.Admin &&
                newRole != UserRole.Admin;

            if (isDemotingActiveAdmin)
            {
                var activeAdminCount = await _context.Users
                    .CountAsync(u =>
                        u.IsActive && u.Role == UserRole.Admin);

                if (activeAdminCount <= 1)
                {
                    throw new InvalidOperationException(
                        "The last active administrator cannot be demoted.");
                }
            }

            user.Role = newRole;

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return user;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}
