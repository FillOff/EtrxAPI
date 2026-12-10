using Etrx.Auth.Domain.Common;
using Etrx.Auth.Domain.Entities;

namespace Etrx.Auth.Application.Interfaces.Repositories;

public interface IBaseRepository<TEntity>
    where TEntity : Entity
{
    Task<PagedResult<TEntity>> GetAllAsync(int pageNumber, int pageSize, CancellationToken cancellationToken);
    Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<Guid> AddAsync(TEntity entity, CancellationToken cancellationToken);
    Task<Guid> UpdateAsync(TEntity entity, CancellationToken cancellationToken);
    Task<Guid> DeleteAsync(TEntity entity, CancellationToken cancellationToken);
}
