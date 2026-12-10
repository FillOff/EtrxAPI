using Etrx.Auth.Api.Binding;
using Etrx.Auth.Api.Extensions;
using Etrx.Auth.Application.Dtos.Auth;
using Etrx.Auth.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Etrx.Auth.Api.Controllers;

[ApiController]
[Route("api/auth/sessions")]
public class SessionsController : ControllerBase
{
    private readonly IAuthService _authService;

    public SessionsController(IAuthService authService)
    {
        _authService = authService;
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
