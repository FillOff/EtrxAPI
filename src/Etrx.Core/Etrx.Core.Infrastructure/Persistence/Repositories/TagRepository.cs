using Etrx.Core.Application.Interfaces.Repositories;
using Etrx.Core.Domain.Entities;
using Etrx.Core.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Etrx.Core.Infrastructure.Persistence.Repositories;

public class TagRepository : GenericRepository<Tag>, ITagRepository
{
    public TagRepository(ApplicationDbContext context) 
        : base(context)
    { }

    public override Task<List<Tag>> GetAllAsync()
    {
        return _dbSet
            .AsNoTracking()
            .OrderByDescending(t => t.Priority)
            .ToListAsync();
    }

    public async Task<List<Tag>> GetByNamesAsync(List<string> names)
    {
        return await _dbSet
            .Where(t => names.Contains(t.Name))
            .ToListAsync();
    }
}