using Etrx.Core.Application.Constants;
using Etrx.Core.Application.Dtos.Contests;
using Etrx.Core.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Etrx.Core.Api.Controllers;

[ApiController]
[Route("api/contests")]
public class ContestsController : ControllerBase
{
    private readonly IContestsService _contestsService;

    public ContestsController(IContestsService contestsService)
    {
        _contestsService = contestsService;
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetContestByIdAsync(
        [FromRoute] int id,
        [FromQuery] string lang = Languages.Ru)
    {
        return Ok(await _contestsService.GetContestByIdAsync(id, lang));
    }

    [HttpGet]
    public async Task<IActionResult> GetContestsByPageWithSortAsync(
        [FromQuery] GetSortContestRequestDto dto)
    {
        return Ok(await _contestsService.GetContestsByPageWithSortAsync(dto));
    }
}