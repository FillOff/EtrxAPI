using Etrx.Auth.Api.Binding;
using Etrx.Auth.Api.Extensions;
using Etrx.Auth.Application.Dtos.Auth;
using Etrx.Auth.Application.Interfaces.Services;
using Etrx.Auth.Application.Options;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Etrx.Auth.Api.Controllers;

[ApiController]
[Route("api/auth/sessions")]
public class SessionsController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly DlApiOptions _dlOptions;

    public SessionsController(IAuthService authService, IOptions<DlApiOptions> dlOptions)
    {
        _authService = authService;
        _dlOptions = dlOptions.Value;
    }

    [HttpPost]
    [ProducesResponseType<AuthTokensResponseDto>(StatusCodes.Status201Created)]
    public async Task<IActionResult> LoginAsync(LoginUserRequestDto request, CancellationToken cancellationToken)
    {
        var result = await _authService.LoginUserAsync(request, cancellationToken);
        return result.ToActionResult(this, StatusCodes.Status201Created);
    }

    [HttpPost("dl")]
    [ProducesResponseType<AuthTokensResponseDto>(StatusCodes.Status201Created)]
    public async Task<IActionResult> LoginWithDlAsync(DlLoginRequestDto request, CancellationToken cancellationToken)
    {
        var result = await _authService.LoginWithDlAsync(request, cancellationToken);
        return result.ToActionResult(this, StatusCodes.Status201Created);
    }

    [HttpPost("dl/cookie")]
    [ProducesResponseType<AuthTokensResponseDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> LoginWithDlCookieAsync(CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(_dlOptions.SessionCookieName))
        {
            return Problem(title: "DL cookie login is not configured.", statusCode: StatusCodes.Status501NotImplemented);
        }

        if (!Request.Cookies.TryGetValue(_dlOptions.SessionCookieName, out var sessionId) ||
            string.IsNullOrWhiteSpace(sessionId))
        {
            return Problem(title: "DL session not found.", statusCode: StatusCodes.Status401Unauthorized);
        }

        var result = await _authService.LoginWithDlAsync(new DlLoginRequestDto(sessionId), cancellationToken);
        return result.ToActionResult(this, StatusCodes.Status201Created);
    }

    [Authorize]
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<SessionResponseDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSessionsAsync([FromCurrentUser] CurrentUser currentUser, CancellationToken cancellationToken)
    {
        var result = await _authService.GetSessionsAsync(currentUser.UserId, currentUser.SessionId, cancellationToken);
        return result.ToActionResult(this);
    }

    [Authorize]
    [HttpDelete("{sessionId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> LogoutSessionAsync(
        Guid sessionId,
        [FromCurrentUser] CurrentUser currentUser,
        CancellationToken cancellationToken)
    {
        var result = await _authService.LogoutSessionAsync(currentUser.UserId, sessionId, cancellationToken);
        return result.ToActionResult(this);
    }

    [Authorize]
    [HttpDelete("current")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> LogoutAsync([FromCurrentUser] CurrentUser currentUser, CancellationToken cancellationToken)
    {
        var result = await _authService.LogoutAsync(currentUser.UserId, currentUser.SessionId, cancellationToken);
        return result.ToActionResult(this);
    }

    [Authorize]
    [HttpDelete]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> LogoutAllAsync([FromCurrentUser] CurrentUser currentUser, CancellationToken cancellationToken)
    {
        var result = await _authService.LogoutAllAsync(currentUser.UserId, cancellationToken);
        return result.ToActionResult(this);
    }
}
