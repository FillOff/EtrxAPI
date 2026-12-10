using Etrx.Auth.Api.Extensions;
using Etrx.Auth.Application.Dtos.Auth;
using Etrx.Auth.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Etrx.Auth.Api.Controllers;

[ApiController]
[Route("api/auth/tokens")]
public class TokensController : ControllerBase
{
    private readonly IAuthService _authService;

    public TokensController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost]
    [ProducesResponseType<AuthTokensResponseDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> RefreshAsync(RefreshTokenRequestDto request, CancellationToken cancellationToken)
    {
        var result = await _authService.RefreshTokensAsync(request, cancellationToken);
        return result.ToActionResult(this);
    }
}
