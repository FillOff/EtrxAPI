using Etrx.Core.Application.Queries.Common;
using Etrx.Core.Domain.Entities;

namespace Etrx.Core.Application.Interfaces.Repositories;

public interface IUsersRepository : IGenericRepository<User>
{
    Task<User?> GetByHandleAsync(string handle);
    Task<User?> ReconcileCodeforcesHandlesAsync(string canonicalHandle, long registrationTimeSeconds,
        IReadOnlyCollection<string> confirmedHandles);
    Task<Dictionary<string, string>> GetCodeforcesAliasesAsync();
    Task<User?> FindByHandleAsync(string handle, CancellationToken cancellationToken);
    Task<User?> FindByIdAsync(Guid userId, CancellationToken cancellationToken);
    Task<bool> DeleteByHandleAsync(string handle);
    Task<List<string>> GetHandlesAsync();
    Task<List<User>> GetWithSortAsync(SortingQueryParameters parameters);
    Task<List<User>> GetStudentsForDlLinkAsync(CancellationToken cancellationToken);
    Task<bool> SetDlIdAsync(Guid id, long dlId, CancellationToken cancellationToken);
}
