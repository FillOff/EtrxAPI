using Etrx.Core.Application.Constants;
using Etrx.Core.Application.Dtos.Problems;
using Etrx.Core.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Etrx.Core.Api.Controllers;

[ApiController]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
[Route("api/problems")]
public class ProblemsController : ControllerBase
{
    private readonly IProblemsService _problemsService;
    private readonly ICurrentUser _currentUser;

    public ProblemsController(IProblemsService problemsService, ICurrentUser currentUser)
    {
        _problemsService = problemsService;
        _currentUser = currentUser;
    }

    [HttpGet("{contestId:int}")]
    public async Task<IActionResult> GetProblemsByContestIdAsync(
        [FromRoute] int contestId,
        [FromQuery] string lang = Languages.Ru)
    {
        return Ok(await _problemsService.GetProblemsByContestIdAsync(contestId, lang));
    }

    [HttpGet]
    public async Task<IActionResult> GetProblemsByPageWithSortAndFilterAsync(
        [FromQuery] GetSortProblemRequestDto dto, CancellationToken cancellationToken)
    {
        dto.CurrentUserId = _currentUser.UserId;

        return Ok(await _problemsService.GetProblemsByPageWithSortAndFilterAsync(dto, cancellationToken));
    }

    [HttpGet("filters")]
    public async Task<IActionResult> GetProblemFiltersAsync([FromQuery] GetSortProblemRequestDto dto, CancellationToken cancellationToken)
    {
        dto.CurrentUserId = _currentUser.UserId;

        return Ok(await _problemsService.GetProblemFiltersAsync(dto, cancellationToken));
    }
}
