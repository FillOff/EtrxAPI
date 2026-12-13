using AutoMapper;
using Etrx.Core.Application.Dtos.Problems;
using Etrx.Core.Application.Dtos.RanklistRows;
using Etrx.Core.Application.Interfaces.Repositories.UnitOfWork;
using Etrx.Core.Application.Interfaces.Services;
using Etrx.Core.Application.Providers;
using Etrx.Core.Application.Queries.Common;
using Etrx.Core.Application.Queries;

namespace Etrx.Core.Application.Services;

public class RanklistRowsService : IRanklistRowsService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public RanklistRowsService(
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<GetRanklistRowsResponseWithPropsDto> GetRanklistRowsWithSortAsync(int contestId, GetRanklistRowsRequestDto dto)
    {
        var queryParams = new RanklistQueryParameters(
            new SortingQueryParameters(dto.SortField, dto.SortOrder),
            contestId,
            dto.ParticipantType,
            dto.Lang);

        var rowsResponse = await _unitOfWork.RanklistRows.GetByContestIdWithSortAndFilterAsync(queryParams);

        var problems = await _unitOfWork.Problems.GetByContestIdAsync(contestId);
        var problemsResponse = _mapper.Map<List<ProblemResponseDto>>(problems, opts =>
        {
            opts.Items["lang"] = dto.Lang;
        });

        return new GetRanklistRowsResponseWithPropsDto(
            Problems: problemsResponse,
            RanklistRows: rowsResponse,
            Properties: SortingFieldsProvider.GetSortFields<GetRanklistRowsResponseDto>());
    }
}