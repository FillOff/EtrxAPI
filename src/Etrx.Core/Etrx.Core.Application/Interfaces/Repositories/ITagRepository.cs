using Etrx.Core.Domain.Entities;

namespace Etrx.Core.Application.Interfaces.Repositories;

public interface ITagRepository : IGenericRepository<Tag>
{
    Task<List<Tag>> GetByNamesAsync(List<string> names);
}