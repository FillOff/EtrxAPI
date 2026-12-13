using Etrx.Loaders.Codeforces.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Etrx.Loaders.Codeforces.Api.Controllers;

[ApiController]
[Route("api/codeforces")]
public class CodeforcesController : ControllerBase
{
    private readonly ICodeforcesLoaderService _loaderService;

    public CodeforcesController(ICodeforcesLoaderService loaderService)
    {
        _loaderService = loaderService;
    }

    [HttpPost("problems")]
    public async Task<IActionResult> PostAndUpdateProblemsFromCodeforcesAsync()
    {
        await _loaderService.UpdateProblemsAsync();

        return Ok();
    }

    [HttpPost("contests")]
    public async Task<IActionResult> PostAndUpdateContestsFromCodeforcesAsync()
    {
        await _loaderService.UpdateContestsAsync();

        return Ok();
    }

    [HttpPost("users")]
    public async Task<IActionResult> PostAndUpdateUsersFromDlCodeforcesAsync()
    {
        await _loaderService.UpdateUsersAsync();

        return Ok();
    }

    [HttpPost("submissions/{contestId:int}")]
    public async Task<IActionResult> PostAndUpdateSubmissionsFromCodeforcesByContestIdAsync([FromRoute] int contestId)
    {
        await _loaderService.UpdateSubmissionsByContestIdAsync(contestId);

        return Ok();
    }

    [HttpPost("submissions")]
    public async Task<IActionResult> PostAndUpdateSubmissionsAsync()
    {
        await _loaderService.UpdateSubmissionsAsync();

        return Ok();
    }

    [HttpPost("ranklistRows/{contestId:int}")]
    public async Task<IActionResult> PostAndUpdateRanklistRowsAsync([FromRoute] int contestId)
    {
        await _loaderService.UpdateRanklistRowsByContestIdAsync(contestId);

        return Ok();
    }
}
