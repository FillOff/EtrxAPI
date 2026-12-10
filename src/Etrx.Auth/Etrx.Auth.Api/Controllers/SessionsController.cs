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

    [Authorize]
    [HttpDelete("current")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> LogoutAsync(CancellationToken cancellationToken)
    {
        if (User.GetUserId() is not { } userId || User.GetSessionId() is not { } sessionId)
        {
            return Unauthorized();
        }

        var result = await _authService.LogoutAsync(userId, sessionId, cancellationToken);
        return result.ToActionResult(this);
    }

    [Authorize]
    [HttpDelete]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> LogoutAllAsync(CancellationToken cancellationToken)
    {
        if (User.GetUserId() is not { } userId)
        {
            return Unauthorized();
        }

        var result = await _authService.LogoutAllAsync(userId, cancellationToken);
        return result.ToActionResult(this);
    }
}
