using Etrx.Core.Application.Dtos.Problems;
using Etrx.Core.Application.Interfaces.Repositories;
using Etrx.Core.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Etrx.Core.Api.Controllers;

[ApiController, Route("api/ladder")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class LadderController(ILadderRepository ladder, ICurrentUser currentUser) : ControllerBase
{
    [HttpGet("levels")]
    public Task<List<LadderLevel>> GetLevels(CancellationToken cancellationToken) =>
        ladder.GetLevelsAsync(cancellationToken);

    [HttpGet("ratings")]
    public Task<List<int>> GetRatings([FromQuery] LadderQuery query, CancellationToken cancellationToken) =>
        ladder.GetRatingsAsync(query, cancellationToken);

    [HttpGet("difficulties")]
    public Task<List<int>> GetDifficulties([FromQuery] LadderQuery query, CancellationToken cancellationToken) =>
        ladder.GetDifficultiesAsync(query, cancellationToken);

    [HttpGet]
    public Task<LadderResponse> Get([FromQuery] LadderQuery query, CancellationToken cancellationToken) =>
        ladder.GetLadderAsync(query, cancellationToken, currentUser.UserId);

    [HttpGet("all-groups")]
    public Task<LadderResponse> GetAllTagGroups(
        [FromQuery] int groupOffset = 0,
        [FromQuery] int? groupLimit = 8,
        CancellationToken cancellationToken = default) =>
        ladder.GetAllTagGroupsAsync(groupOffset, groupLimit, cancellationToken);

    [HttpGet("statistics")]
    public Task<List<LadderStatistic>> GetStatistics([FromQuery] LadderQuery query, CancellationToken cancellationToken) =>
        ladder.GetStatisticsAsync(query, cancellationToken);

    [HttpGet("participants")]
    public Task<LadderParticipantReport> GetParticipants([FromQuery] LadderQuery query,
        [FromQuery] bool exactTags, CancellationToken cancellationToken) =>
        ladder.GetParticipantsAsync(query, exactTags, cancellationToken);

    [HttpGet("report")]
    public Task<LadderReportResponse> GetReport([FromQuery] LadderQuery query,
        [FromQuery] bool exactTags, CancellationToken cancellationToken) =>
        ladder.GetReportAsync(query, exactTags, cancellationToken);
}