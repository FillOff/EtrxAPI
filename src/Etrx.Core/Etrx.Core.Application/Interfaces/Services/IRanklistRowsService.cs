using Etrx.Core.Application.Dtos.RanklistRows;

namespace Etrx.Core.Application.Interfaces.Services;

public interface IRanklistRowsService
{
    Task<GetRanklistRowsResponseWithPropsDto> GetRanklistRowsWithSortAsync(int contestId, GetRanklistRowsRequestDto dto);
}