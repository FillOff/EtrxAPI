using Etrx.Core.Domain.Entities;

namespace Etrx.Core.Application.Interfaces.Repositories;

public interface IProblemResultsRepository : IGenericRepository<ProblemResult>  
{
    Task<List<ProblemResult>> GetByRanklistRowIdsAsync(List<Guid> ranklistRowIds);
}