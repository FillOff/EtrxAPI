using Etrx.Core.Application.Interfaces.Repositories;
using Etrx.Core.Domain.Entities;
using Etrx.Core.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Etrx.Core.Infrastructure.Persistence.Repositories;

public class ContestTranslationsRepository : GenericRepository<ContestTranslation>, IContestTranslationsRepository
{
    public ContestTranslationsRepository(ApplicationDbContext context)
        : base(context)
    { }

    public async Task<List<ContestTranslation>> GetByContestIdsAndLanguageAsync(List<Guid> contestIds, string languageCode)
    {
        if (contestIds is null || contestIds.Count == 0)
        {
            return [];
        }

        return await _dbSet
            .AsNoTracking()
            .Where(ct =>
                ct.LanguageCode == languageCode &&
                contestIds.Contains(ct.ContestId))
            .ToListAsync();
    }

}
