using System.Text.Json;
using AutoMapper;
using Etrx.Core.Application.Dtos.Problems;
using Etrx.Core.Application.Dtos.RanklistRows;
using Etrx.Core.Application.Interfaces.Api;
using Etrx.Core.Application.Interfaces.Repositories.UnitOfWork;
using Etrx.Core.Application.Interfaces.Services;
using Etrx.Core.Application.Providers;
using Etrx.Core.Application.Queries.Common;
using Etrx.Core.Application.Queries;
using Microsoft.Extensions.Logging;

namespace Etrx.Core.Application.Services;

public class RanklistRowsService : IRanklistRowsService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICodeforcesRatingChangesClient _ratingChangesClient;
    private readonly ILogger<RanklistRowsService> _logger;

    public RanklistRowsService(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ICodeforcesRatingChangesClient ratingChangesClient,
        ILogger<RanklistRowsService> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _ratingChangesClient = ratingChangesClient;
        _logger = logger;
    }

    public async Task<GetRanklistRowsResponseWithPropsDto> GetRanklistRowsWithSortAsync(int contestId, GetRanklistRowsRequestDto dto)
    {
        var queryParams = new RanklistQueryParameters(
            new SortingQueryParameters(dto.SortField, dto.SortOrder),
            contestId,
            dto.ParticipantType,
            dto.Lang);

        var rowsResponse = await _unitOfWork.RanklistRows.GetByContestIdWithSortAndFilterAsync(queryParams);
        try
        {
            var changes = await _ratingChangesClient.GetRatingChangesAsync(contestId);
            foreach (var row in rowsResponse)
            {
                row.RatingDelta = changes.TryGetValue(row.Handle, out var delta) ? delta : null;
            }
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogWarning(exception, "Could not load Codeforces rating changes for contest {ContestId}", contestId);
        }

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