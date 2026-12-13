using EFCore.BulkExtensions;
using Etrx.Core.Application.Interfaces.Repositories;
using Etrx.Core.Application.Specifications;
using Etrx.Core.Domain.Entities;
using Etrx.Core.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Etrx.Core.Infrastructure.Persistence.Repositories;

public class GenericRepository<TEntity> : IGenericRepository<TEntity> 
    where TEntity : Entity
{
    protected readonly ApplicationDbContext _context;
    protected readonly DbSet<TEntity> _dbSet;

    public GenericRepository(ApplicationDbContext context)
    {
        _context = context;
        _dbSet = context.Set<TEntity>();
    }

    public virtual async Task<List<TEntity>> GetAllAsync()
    {
        return await _dbSet
            .AsNoTracking()
            .ToListAsync();
    }

    public virtual async Task<TEntity?> GetByKeyAsync(Guid key)
    {
        return await _dbSet.FindAsync(key);
    }

    public virtual async Task AddAsync(TEntity entity)
    {
        await _dbSet.AddAsync(entity);
    }

    public virtual async Task AddRangeAsync(IList<TEntity> entities)
    {
        await _dbSet.AddRangeAsync(entities);
    }

    public virtual void Update(TEntity entity)
    {
        _dbSet.Update(entity);
    }

    public virtual void Delete(TEntity entity)
    {
        _dbSet.Remove(entity);
    }

    public virtual async Task InsertOrUpdateAsync(List<TEntity> entities)
    {
        await _context.BulkInsertOrUpdateAsync(entities);
    }

    protected static IQueryable<TEntity> ApplySpecification(BaseSpecification<TEntity> spec, IQueryable<TEntity> query)
    {
        if (spec.FilterCondition is not null)
        {
            query = query.Where(spec.FilterCondition);
        }

        if (spec.OrderBy is not null)
        {
            query = query.OrderBy(spec.OrderBy);
        }
        else if (spec.OrderByDescending is not null)
        {
            query = query.OrderByDescending(spec.OrderByDescending);
        }

        return query;
    }
}
