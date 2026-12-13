using Etrx.Core.Application.Dtos.Problems;

namespace Etrx.Core.Application.Dtos.RanklistRows;

public record class GetRanklistRowsResponseWithPropsDto(
    IEnumerable<ProblemResponseDto> Problems,
    IEnumerable<GetRanklistRowsResponseDto> RanklistRows,
    IEnumerable<string> Properties);