using Etrx.Core.Application.Constants;
using Etrx.Core.Application.Dtos.Settings;
using Etrx.Core.Application.Exceptions;
using Etrx.Core.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Etrx.Core.Api.Controllers;

[ApiController]
[Route("api/settings")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class SettingsController : ControllerBase
{
    private readonly IUserSettingsService _settingsService;
    private readonly ICurrentUser _currentUser;
    private Guid UserId => _currentUser.UserId ?? throw new UnauthorizedException("Authentication is required.");

    public SettingsController(IUserSettingsService settingsService, ICurrentUser currentUser)
    {
        _settingsService = settingsService;
        _currentUser = currentUser;
    }

    [HttpGet]
    public async Task<IActionResult> GetAsync(CancellationToken cancellationToken)
    {
        return Ok(await _settingsService.GetAsync(UserId, cancellationToken));
    }

    [HttpPut]
    public async Task<IActionResult> UpdateAsync(UpdateUserSettingsRequestDto request, CancellationToken cancellationToken)
    {
        return Ok(await _settingsService.UpdateAsync(UserId, request, cancellationToken));
    }

    [HttpPut("filter-panels/{page}")]
    public async Task<IActionResult> SetFilterPanelAsync(string page, UpdateFilterPanelRequestDto request,
        CancellationToken cancellationToken)
    {
        return Ok(await _settingsService.SetFilterPanelAsync(UserId, page, request, cancellationToken));
    }

    [HttpGet("filters/{page}")]
    public async Task<IActionResult> GetPageFiltersAsync(string page, CancellationToken cancellationToken)
    {
        return Ok(await _settingsService.GetPageFiltersAsync(UserId, page, cancellationToken));
    }

    [HttpPut("filters/{page}")]
    [RequestSizeLimit(RequestLimits.PreferencesBodyBytes)]
    public async Task<IActionResult> SavePageFiltersAsync(string page, PageFiltersDto request, CancellationToken cancellationToken)
    {
        await _settingsService.SavePageFiltersAsync(UserId, page, request, cancellationToken);
        return NoContent();
    }

    [HttpPut("accounts/{source}")]
    public async Task<IActionResult> LinkAccountAsync(string source, LinkUserAccountRequestDto request,
        CancellationToken cancellationToken)
    {
        return Ok(await _settingsService.LinkAccountAsync(UserId, source, request, cancellationToken));
    }

    [HttpDelete("accounts/{source}")]
    public async Task<IActionResult> UnlinkAccountAsync(string source, CancellationToken cancellationToken)
    {
        await _settingsService.UnlinkAccountAsync(UserId, source, cancellationToken);
        return NoContent();
    }
}
