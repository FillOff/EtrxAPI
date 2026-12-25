using Etrx.Core.Application.Dtos.Submissions;
using Etrx.Core.Application.Interfaces.Api;
using Etrx.Core.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Etrx.Core.Api.Controllers;

[ApiController]
[Route("api/submissions")]
public class SubmissionsController : ControllerBase
{
    private readonly ISubmissionsService _submissionsService;
    private readonly ICodeforcesSourceClient _sourceClient;

    public SubmissionsController(ISubmissionsService submissionsService, ICodeforcesSourceClient sourceClient)
    {
        _submissionsService = submissionsService;
        _sourceClient = sourceClient;
    }

    [HttpGet("{submissionId:long}/source")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> GetSubmissionSourceAsync(
        [FromRoute] long submissionId,
        [FromQuery] int contestId,
        [FromQuery] bool gym,
        [FromQuery] string? source,
        CancellationToken cancellationToken)
    {
        if (contestId <= 0 || submissionId <= 0)
            return BadRequest(new { message = "contestId and submissionId must be positive." });

        var result = await _sourceClient.GetSourceAsync(contestId, (ulong)submissionId, gym, source, cancellationToken);
        return result is null
            ? NotFound(new { message = "Solution source is not available." })
            : Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetUsersProtocolAsync(
        [FromQuery] GetUsersProtocolRequestDto dto)
    {
        return Ok(await _submissionsService.GetUsersProtocolAsync(dto));
    }

    [HttpGet("results")]
    public async Task<IActionResult> GetDivisionResultsAsync(
        [FromQuery] GetDivisionResultsRequestDto dto, CancellationToken cancellationToken)
    {
        return Ok(await _submissionsService.GetDivisionResultsAsync(dto, cancellationToken));
    }

    [HttpGet("results-matrix")]
    public async Task<IActionResult> GetResultsMatrixAsync(
        [FromQuery] GetDivisionResultsRequestDto dto, CancellationToken cancellationToken)
    {
        return Ok(await _submissionsService.GetResultsMatrixAsync(dto, cancellationToken));
    }

    [HttpGet("results-standings")]
    public async Task<IActionResult> GetResultsStandingsAsync(
        [FromQuery] GetDivisionResultsRequestDto dto, CancellationToken cancellationToken)
    {
        return Ok(await _submissionsService.GetResultsStandingsAsync(dto, cancellationToken));
    }

    [HttpGet("results-by-type")]
    public async Task<IActionResult> GetResultsByTypeAsync(
        [FromQuery] GetDivisionResultsRequestDto dto, CancellationToken cancellationToken)
    {
        return Ok(await _submissionsService.GetResultsByTypeAsync(dto, cancellationToken));
    }

    [HttpGet("results-tasks/{handle}")]
    public async Task<IActionResult> GetResultsTasksAsync(
        [FromRoute] string handle,
        [FromQuery] GetDivisionResultsRequestDto dto,
        CancellationToken cancellationToken)
    {
        return Ok(await _submissionsService.GetResultsTasksAsync(handle, dto, cancellationToken));
    }

    [HttpGet("results-by-tags")]
    public async Task<IActionResult> GetResultsByTagsAsync(
        [FromQuery] GetTagResultsRequestDto dto, CancellationToken cancellationToken)
    {
        return Ok(await _submissionsService.GetResultsByTagsAsync(dto, cancellationToken));
    }

    [HttpGet("results-tag-tasks/{handle}/{tag}")]
    public async Task<IActionResult> GetResultsTagTasksAsync(
        [FromRoute] string handle, [FromRoute] string tag,
        [FromQuery] GetTagResultsRequestDto dto, CancellationToken cancellationToken)
    {
        return Ok(await _submissionsService.GetResultsTagTasksAsync(handle, tag, dto, cancellationToken));
    }

    [HttpGet("results-summary")]
    public async Task<IActionResult> GetResultsSummaryAsync(
        [FromQuery] GetDivisionResultsRequestDto dto, CancellationToken cancellationToken)
    {
        return Ok(await _submissionsService.GetResultsSummaryAsync(dto, cancellationToken));
    }

    [HttpGet("{handle}")]
    public async Task<IActionResult> GetUserContestProtocolAsync(
        [FromRoute] string handle,
        [FromQuery] GetUserContestProtocolRequestDto dto)
    {
        return Ok(await _submissionsService.GetUserProtocolAsync(handle, dto));
    }

    [HttpGet("{handle}/{contestId:int}")]
    public async Task<IActionResult> GetUserContestProtocolAsync(
        [FromRoute] string handle,
        [FromRoute] int contestId,
        [FromQuery] GetUserContestProtocolRequestDto dto)
    {
        return Ok(await _submissionsService.GetUserContestProtocolAsync(handle, contestId, dto));
    }

    [HttpPost("{handle}/tasks")]
    public async Task<IActionResult> GetUserTasksProtocolAsync(
        [FromRoute] string handle,
        [FromBody] GetUserTasksProtocolRequestDto request,
        CancellationToken cancellationToken)
    {
        return Ok(await _submissionsService.GetUserTasksProtocolAsync(handle, request.Tasks, cancellationToken));
    }
}
