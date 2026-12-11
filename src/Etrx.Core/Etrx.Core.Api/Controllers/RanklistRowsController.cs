using Etrx.Core.Application.Dtos.RanklistRows;
using Etrx.Core.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Etrx.Core.Api.Controllers;

[ApiController]
[Route("api/ranklistRows")]
public class RanklistRowsController : ControllerBase
{
    private readonly IRanklistRowsService _ranklistRowsService;

    public RanklistRowsController(IRanklistRowsService ranklistRowsService)
    {
        _ranklistRowsService = ranklistRowsService;
    }

    [HttpGet("{contestId:int}")]
    public async Task<IActionResult> GetRanklistRowsByContestIdWithSortAsync(
        [FromRoute] int contestId,
        [FromQuery] GetRanklistRowsRequestDto dto)
    {
        return Ok(await _ranklistRowsService.GetRanklistRowsWithSortAsync(contestId, dto));
    }
}
