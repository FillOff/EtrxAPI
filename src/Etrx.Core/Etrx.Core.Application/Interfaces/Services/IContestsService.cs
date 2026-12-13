using Etrx.Core.Application.Dtos.Contests;

namespace Etrx.Core.Application.Interfaces.Services;

public interface IContestsService
{
    Task<ContestResponseDto?> GetContestByIdAsync(int contestId, string lang);
    Task<ContestWithPropsResponseDto> GetContestsByPageWithSortAsync(GetSortContestRequestDto dto);
}