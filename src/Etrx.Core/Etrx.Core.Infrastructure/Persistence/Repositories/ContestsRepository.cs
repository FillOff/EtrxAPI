using System.Linq.Dynamic.Core;
using AutoMapper.QueryableExtensions;
using AutoMapper;
using Etrx.Core.Application.Constants;
using Etrx.Core.Application.Dtos.Common;
using Etrx.Core.Application.Interfaces.Repositories;
using Etrx.Core.Application.Queries.Common;
using Etrx.Core.Application.Specifications;
using Etrx.Core.Domain.Entities;
using Etrx.Core.Infrastructure.Persistence;
using LinqKit;
using Microsoft.EntityFrameworkCore;

namespace Etrx.Core.Infrastructure.Persistence.Repositories;

public class ContestsRepository : GenericRepository<Contest>, IContestsRepository
{
    private readonly IMapper _mapper;

    public ContestsRepository(ApplicationDbContext context, IMapper mapper)
        : base(context)
    { 
        _mapper = mapper;    
    }

    public override async Task<List<Contest>> GetAllAsync()
    {
        return await _dbSet
            .AsNoTracking()
            .Include(c => c.ContestTranslations)
            .ToListAsync();
    }

    public async Task<Contest?> GetByContestIdAsync(int key)
    {
        return await _dbSet
            .AsNoTracking()
            .Include(c => c.ContestTranslations)
            .FirstOrDefaultAsync(c => c.ContestId == key);
    }

    public async Task<List<string>> GetAllDivisionsAsync()
    {
        return await _dbSet
            .AsNoTracking()
            .Where(c => !string.IsNullOrEmpty(c.Division))
            .Select(c => c.Division)
            .Distinct()
            .OrderBy(d => d)
            .ToListAsync();
    }

    public async Task<List<Contest>> GetLast10Async()
    {
        return await _dbSet
            .AsNoTracking()
            .Include(c => c.ContestTranslations)
            .Where(c => c.Phase == ContestPhases.Finished && !c.IsContestLoaded)
            .OrderByDescending(c => c.StartTime)
            .Take(10)
            .ToListAsync();
    }

    public async Task<PagedResultDto<TResult>> GetPagedAsync<TResult>(
        BaseSpecification<Contest> spec,
        PaginationQueryParameters pagination,
        string lang)
    {
        var query = _dbSet
            .AsNoTracking()
            .AsExpandable();

        query = ApplySpecification(spec, query);

        var projectedQuery = query.ProjectTo<TResult>(_mapper.ConfigurationProvider, new { lang });

        var totalCount = await projectedQuery.CountAsync();

        var items = await projectedQuery
            .Skip((pagination.Page - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToListAsync();

        return new PagedResultDto<TResult>
        {
            Items = items,
            TotalItemsCount = totalCount,
            TotalPagesCount = (totalCount > 0) ? (int)Math.Ceiling(totalCount / (double)pagination.PageSize) : 0
        };
    }

    public async Task<List<Contest>> GetByContestIdsAsync(List<int> contestIds)
    {
        if (contestIds is null || contestIds.Count == 0)
        {
            return [];
        }

        return await _dbSet
            .AsNoTracking()
            .Include(c => c.ContestTranslations)
            .Where(c => contestIds.Contains(c.ContestId))
            .ToListAsync();
    }

    public async Task MarkAsLoadedAsync(int contestId)
    {
        await _dbSet
            .Where(contest => contest.ContestId == contestId)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(contest => contest.IsContestLoaded, true));
    }

    public async Task IncrementSyncAttemptsAsync(int contestId)
    {
        await _dbSet
            .Where(contest => contest.ContestId == contestId)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(contest => contest.SyncAttempts, contest => contest.SyncAttempts + 1));
    }

}
