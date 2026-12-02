using Etrx.Auth.Domain.Entities;

namespace Etrx.Auth.Domain.Common;

public class PagedResult<TEntity>
    where TEntity : Entity
{
    public IList<TEntity> Entities { get; set; } = [];
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages { get; set; }
}
