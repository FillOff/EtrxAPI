using Etrx.Core.Application.Constants;
using Etrx.Core.Application.Dtos.Problems;
using Etrx.Core.Application.Exceptions;
using Etrx.Core.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Etrx.Core.Api.Controllers;

[ApiController]
[Route("api/problems/preferences")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class ProblemPreferencesController : ControllerBase
{
    private readonly IProblemPreferencesService _preferencesService;
    private readonly ICurrentUser _currentUser;
    private readonly IUserSettingsService _settingsService;
    private Guid UserId => _currentUser.UserId ?? throw new UnauthorizedException("Authentication is required.");

    public ProblemPreferencesController(IProblemPreferencesService preferencesService, ICurrentUser currentUser,
        IUserSettingsService settingsService)
    {
        _preferencesService = preferencesService;
        _currentUser = currentUser;
        _settingsService = settingsService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAsync(CancellationToken cancellationToken)
    {
        return Ok(await _preferencesService.GetAsync(UserId, cancellationToken));
    }

    [HttpPut]
    [RequestSizeLimit(RequestLimits.PreferencesBodyBytes)]
    public async Task<IActionResult> SaveAsync(SaveProblemPreferencesRequestDto request, CancellationToken cancellationToken)
    {
        await _preferencesService.SaveAsync(UserId, await GetHandleAsync(cancellationToken), request, cancellationToken);
        return NoContent();
    }

    private Task<string> GetHandleAsync(CancellationToken cancellationToken) =>
        _settingsService.GetRequiredHandleAsync(UserId, Sources.Codeforces, cancellationToken);
}
