using Etrx.Core.Application.Exceptions;
using Etrx.Core.Application.Interfaces.Repositories.UnitOfWork;
using Etrx.Core.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Etrx.Core.Infrastructure.Persistence.UnitOfWork;

public sealed class TransactionExecutor : ITransactionExecutor
{
    private readonly ApplicationDbContext _dbContext;

    public TransactionExecutor(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<T> ExecuteAsync<T>(Func<Task<T>> action, CancellationToken cancellationToken)
    {
        await using var transaction = _dbContext.Database.IsRelational()
            ? await _dbContext.Database.BeginTransactionAsync(cancellationToken) : null;
        try
        {
            var result = await action();
            if (transaction is not null)
            {
                await transaction.CommitAsync(cancellationToken);
            }
            return result;
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            throw new ConflictException("The record already exists.");
        }
    }
}
