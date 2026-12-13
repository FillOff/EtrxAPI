using Etrx.Core.Domain.Entities;

namespace Etrx.Core.Application.Interfaces.Repositories;

public interface IContestTranslationsRepository : IGenericRepository<ContestTranslation>
{
    Task<List<ContestTranslation>> GetByContestIdsAndLanguageAsync(List<Guid> contestIds, string languageCode);
}