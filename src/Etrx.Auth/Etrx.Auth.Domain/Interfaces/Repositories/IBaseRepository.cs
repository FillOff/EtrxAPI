using Etrx.Auth.Domain.Common;
using Etrx.Auth.Domain.Entities;

namespace Etrx.Auth.Domain.Interfaces.Repositories;

public interface IBaseRepository<TEntity>
    where TEntity : Entity
{
    Task<PagedResult<TEntity>> GetAllAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Guid> AddAsync(TEntity entity, CancellationToken cancellationToken = default);
    Task<Guid> UpdateAsync(TEntity entity, CancellationToken cancellationToken = default);
    Task<Guid> DeleteAsync(TEntity entity, CancellationToken cancellationToken = default);
}
