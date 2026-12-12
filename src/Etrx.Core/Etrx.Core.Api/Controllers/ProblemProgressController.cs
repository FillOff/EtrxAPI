using Etrx.Core.Application.Constants;
using Etrx.Core.Application.Dtos.Problems;
using Etrx.Core.Application.Exceptions;
using Etrx.Core.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Etrx.Core.Api.Controllers;

[ApiController, Route("api/problems/progress")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class ProblemProgressController : ControllerBase
{
    private readonly IProblemProgressService _progressService;
    private readonly ICurrentUser _currentUser;
    private readonly IUserSettingsService _settingsService;
    private Guid UserId => _currentUser.UserId ?? throw new UnauthorizedException("Authentication is required.");

    public ProblemProgressController(IProblemProgressService progressService, ICurrentUser currentUser,
        IUserSettingsService settingsService)
    {
        _progressService = progressService;
        _currentUser = currentUser;
        _settingsService = settingsService;
    }

    [HttpPut("{contestId:int}/{index}/deferral")]
    public async Task<IActionResult> SetDeferredAsync(int contestId, string index,
        SetDeferredRequestDto request, CancellationToken cancellationToken)
    {
        await _progressService.SetDeferredAsync(UserId, await GetHandleAsync(cancellationToken), contestId, index, request, cancellationToken);
        return NoContent();
    }

    [HttpPost("synchronizations")]
    public async Task<IActionResult> SyncAsync(CancellationToken cancellationToken)
    {
        return Ok(await _progressService.SyncAsync(UserId, await GetHandleAsync(cancellationToken), cancellationToken));
    }

    private Task<string> GetHandleAsync(CancellationToken cancellationToken) =>
        _settingsService.GetRequiredHandleAsync(UserId, Sources.Codeforces, cancellationToken);
}
