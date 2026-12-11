using Etrx.Core.Application.Constants;
using Etrx.Core.Application.Dtos.Problems;
using Etrx.Core.Application.Exceptions;
using Etrx.Core.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Etrx.Core.Api.Controllers;

[ApiController]
[Route("api/ladder/preferences")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class LadderPreferencesController : ControllerBase
{
    private readonly IProblemPreferencesService _preferencesService;
    private readonly ICurrentUser _currentUser;
    private Guid UserId => _currentUser.UserId ?? throw new UnauthorizedException("Authentication is required.");
    private string Handle => _currentUser.Handle ?? throw new ForbiddenException("Codeforces handle is not linked to the account.");

    public LadderPreferencesController(IProblemPreferencesService preferencesService, ICurrentUser currentUser)
    {
        _preferencesService = preferencesService;
        _currentUser = currentUser;
    }

    [HttpGet]
    public async Task<IActionResult> GetAsync(CancellationToken cancellationToken)
    {
        return Ok(await _preferencesService.GetAsync(UserId, cancellationToken, ladder: true));
    }

    [HttpPut]
    [RequestSizeLimit(RequestLimits.PreferencesBodyBytes)]
    public async Task<IActionResult> SaveAsync(SaveProblemPreferencesRequestDto request, CancellationToken cancellationToken)
    {
        await _preferencesService.SaveAsync(UserId, Handle, request, cancellationToken, ladder: true);
        return NoContent();
    }
}
