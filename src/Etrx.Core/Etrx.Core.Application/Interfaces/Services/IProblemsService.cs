using Etrx.Core.Application.Dtos.Problems;

namespace Etrx.Core.Application.Interfaces.Services;

public interface IProblemsService
{
    Task<List<ProblemResponseDto>> GetProblemsByContestIdAsync(int contestId, string lang);
    Task<ProblemWithPropsResponseDto> GetProblemsByPageWithSortAndFilterAsync(GetSortProblemRequestDto dto, CancellationToken cancellationToken = default);
    Task<GetProblemFiltersResponseDto> GetProblemFiltersAsync(GetSortProblemRequestDto dto, CancellationToken cancellationToken = default);
}