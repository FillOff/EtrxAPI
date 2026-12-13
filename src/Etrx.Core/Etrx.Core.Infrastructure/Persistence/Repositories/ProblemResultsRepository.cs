using Etrx.Core.Application.Interfaces.Repositories;
using Etrx.Core.Domain.Entities;
using Etrx.Core.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Etrx.Core.Infrastructure.Persistence.Repositories;

public class ProblemResultsRepository : GenericRepository<ProblemResult>, IProblemResultsRepository
{
    public ProblemResultsRepository(ApplicationDbContext context)
        : base(context)
    { }

    public async Task<List<ProblemResult>> GetByRanklistRowIdsAsync(List<Guid> ranklistRowIds)
    {
        if (ranklistRowIds is null || ranklistRowIds.Count == 0)
        {
            return [];
        }

        return await _dbSet
            .AsNoTracking()
            .Where(pr => ranklistRowIds.Contains(pr.RanklistRowId))
            .ToListAsync();
    }
}
