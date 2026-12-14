using System.Linq.Dynamic.Core;
using Etrx.Core.Application.Constants;
using Etrx.Core.Application.Interfaces.Repositories;
using Etrx.Core.Application.Queries.Common;
using Etrx.Core.Domain.Entities;
using Etrx.Core.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Etrx.Core.Infrastructure.Persistence.Repositories;

public class UsersRepository : GenericRepository<User>, IUsersRepository
{
    public UsersRepository(ApplicationDbContext context)
        : base(context)
    { }

    public async Task<User?> GetByHandleAsync(string handle)
    {
        return await _dbSet
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Handle == handle);
    }

    public async Task<bool> DeleteByHandleAsync(string handle)
    {
        return await _dbSet
            .Where(u => u.Handle == handle)
            .ExecuteDeleteAsync() > 0;
    }

    public Task<User?> FindByHandleAsync(string handle, CancellationToken cancellationToken)
    {
        var normalizedHandle = handle.Trim().ToLowerInvariant();
        return _dbSet.AsNoTracking().SingleOrDefaultAsync(user => user.Handle.ToLower() == normalizedHandle, cancellationToken);
    }

    public Task<User?> FindByIdAsync(Guid userId, CancellationToken cancellationToken)
    {
        return _dbSet.AsNoTracking().SingleOrDefaultAsync(user => user.Id == userId, cancellationToken);
    }

    public async Task<List<string>> GetHandlesAsync()
    {
        return await _dbSet
            .AsNoTracking()
            .Select(u => u.Handle)
            .ToListAsync();
    }

    public Task<List<User>> GetStudentsForDlLinkAsync(CancellationToken cancellationToken)
    {
        return _dbSet
            .AsNoTracking()
            .Select(u => new User { Id = u.Id, Handle = u.Handle, DlId = u.DlId, FirstName = u.FirstName, LastName = u.LastName })
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> SetDlIdAsync(Guid id, long dlId, CancellationToken cancellationToken)
    {
        return await _dbSet
            .Where(u => u.Id == id && u.DlId == null)
            .ExecuteUpdateAsync(set => set.SetProperty(u => u.DlId, dlId), cancellationToken) > 0;
    }

    public async Task<List<User>> GetWithSortAsync(SortingQueryParameters parameters)
    {
        string order = parameters.SortOrder == true ? SortOrders.Asc : SortOrders.Desc;

        return await _dbSet
            .AsNoTracking()
            .OrderBy($"{parameters.SortField} {order}")
            .ToListAsync();
    }
}
