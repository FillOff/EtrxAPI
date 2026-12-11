using Etrx.Loaders.IoiCodeforces.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Etrx.Loaders.IoiCodeforces.Api.Controllers;

[ApiController]
[Route("api/ioiCodeforces")]
public class IoiCodeforcesController : ControllerBase
{
    private readonly IIoiCodeforcesLoaderService _loaderService;

    public IoiCodeforcesController(IIoiCodeforcesLoaderService loaderService)
    {
        _loaderService = loaderService;
    }

    [HttpPost("contests")]
    public async Task<IActionResult> GetContestsAsync()
    {
        await _loaderService.UpdateContestsAsync();

        return Ok();
    }

    [HttpPost("ranklistRows/{contestId:int}")]
    public async Task<IActionResult> GetStandingsAsync([FromRoute] int contestId)
    {
        await _loaderService.UpdateRanklistRowsByContestIdAsync(contestId);

        return Ok();
    }
}
