using Etrx.Core.Application.Dtos.Common;
using Etrx.Core.Application.Dtos.Problems;
using Etrx.Core.Application.Queries.Common;
using Etrx.Core.Application.Specifications;
using Etrx.Core.Domain.Entities;

namespace Etrx.Core.Application.Interfaces.Repositories;

public interface IProblemsRepository : IGenericRepository<Problem>
{
    new Task<List<Problem>> GetAllAsync();
    Task<Problem?> GetByContestIdAndIndexAsync(int contestId, string index);
    Task<List<Problem>> GetByContestIdAsync(int contestId);
    Task<List<string>> GetIndexesByContestIdAsync(int contestId);
    Task<PagedResultDto<TResult>> GetPagedAsync<TResult>(BaseSpecification<Problem> spec, PaginationQueryParameters pagination, string lang, Guid? userId = null, string[]? statuses = null, bool hideSolved = false, CancellationToken cancellationToken = default);
    Task<List<Problem>> GetByContestAndIndexAsync(List<(int ContestId, string Index)> identifiers);
    Task<GetProblemFiltersResponseDto> GetProblemFiltersAsync(GetSortProblemRequestDto dto, CancellationToken cancellationToken = default);
    Task<ProblemFiltersDto> GetAbsoluteBoundsAsync();
}
