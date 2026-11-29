using Application.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace Infrastructure.Persistence;

public class UnitOfWork : IUnitOfWork
{
    private const int MaxDeadlockRetries = 3;
    private readonly AppDbContext _context;

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
    }

    public async Task<T> ExecuteInTransactionAsync<T>(Func<Task<T>> operation)
    {
        for (var attempt = 1; ; attempt++)
        {
            await using var transaction = await _context.Database
                .BeginTransactionAsync(IsolationLevel.Serializable);

            try
            {
                var result = await operation();
                await transaction.CommitAsync();
                return result;
            }
            catch (Exception exception) when (
                IsSqlServerDeadlock(exception) && attempt < MaxDeadlockRetries)
            {
                await transaction.RollbackAsync();
                _context.ChangeTracker.Clear();

                // SQL Server has already rolled back the deadlock victim.
                // Retry the complete unit of work in a fresh transaction.
                await Task.Delay(TimeSpan.FromMilliseconds(40 * attempt));
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }

    private static bool IsSqlServerDeadlock(Exception exception)
    {
        for (var current = exception; current is not null; current = current.InnerException)
        {
            if (current is SqlException sqlException && sqlException.Number == 1205)
                return true;
        }

        return false;
    }
}
