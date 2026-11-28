
using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class NotificationRepository : INotificationRepository
{
    private readonly AppDbContext _context;

    public NotificationRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddIfNotExistsAsync(Notification notification)
    {
        _context.Notifications.Add(notification);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (IsDuplicateKeyException(ex))
        {
            // Another request already inserted this notification.
            // Ignore the duplicate and keep the transaction usable.
            _context.Entry(notification).State = EntityState.Detached;
        }
    }

    public async Task<List<Notification>> GetByUserIdAsync(Guid userId)
    {
        return await _context.Notifications
            .AsNoTracking()
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync();
    }

    private static bool IsDuplicateKeyException(DbUpdateException exception)
    {
        var sqlException = exception.GetBaseException() as SqlException;

        return sqlException is not null &&
               (sqlException.Number == 2601 || sqlException.Number == 2627);
    }
}
