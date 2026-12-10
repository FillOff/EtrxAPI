using Etrx.Auth.Api.Extensions;
using Etrx.Auth.Application.Dtos.Auth;
using Etrx.Auth.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Etrx.Auth.Api.Controllers;

[ApiController]
[Route("api/auth/users")]
public class UsersController : ControllerBase
{
    private readonly IAuthService _authService;

    public UsersController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost]
    [ProducesResponseType<AuthTokensResponseDto>(StatusCodes.Status201Created)]
    public async Task<IActionResult> RegisterAsync(RegisterUserRequestDto request, CancellationToken cancellationToken)
    {
        var result = await _authService.RegisterUserAsync(request, cancellationToken);
        return result.ToActionResult(this, StatusCodes.Status201Created);
    }
}
