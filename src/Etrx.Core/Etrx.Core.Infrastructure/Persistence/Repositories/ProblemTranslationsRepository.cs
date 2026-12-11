using Etrx.Core.Application.Interfaces.Repositories;
using Etrx.Core.Domain.Entities;
using Etrx.Core.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Etrx.Core.Infrastructure.Persistence.Repositories;

public class ProblemTranslationsRepository : GenericRepository<ProblemTranslation>, IProblemTranslationsRepository
{
    public ProblemTranslationsRepository(ApplicationDbContext context)
        : base(context)
    { }

    public async Task<List<ProblemTranslation>> GetByProblemIdsAndLanguageAsync(List<Guid> problemIds, string languageCode)
    {
        if (problemIds is null || problemIds.Count == 0)
        {
            return [];
        }

        return await _dbSet
            .Where(pt => 
                pt.LanguageCode == languageCode && 
                problemIds.Contains(pt.ProblemId))
            .ToListAsync();
    }
}
