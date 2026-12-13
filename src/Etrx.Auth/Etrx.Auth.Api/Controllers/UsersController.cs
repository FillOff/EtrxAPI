using Etrx.Auth.Api.Binding;
using Etrx.Auth.Api.Extensions;
using Etrx.Auth.Application.Dtos.Auth;
using Etrx.Auth.Application.Dtos.Users;
using Etrx.Auth.Application.Interfaces.Services;
using Etrx.Auth.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Etrx.Auth.Api.Controllers;

[ApiController]
[Route("api/auth/users")]
public class UsersController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IUserService _userService;

    public UsersController(IAuthService authService, IUserService userService)
    {
        _authService = authService;
        _userService = userService;
    }

    [HttpPost]
    [ProducesResponseType<AuthTokensResponseDto>(StatusCodes.Status201Created)]
    public async Task<IActionResult> RegisterAsync(RegisterUserRequestDto request, CancellationToken cancellationToken)
    {
        var result = await _authService.RegisterUserAsync(request, cancellationToken);
        return result.ToActionResult(this, StatusCodes.Status201Created);
    }

    [Authorize]
    [HttpPut]
    [ProducesResponseType<UserResponseDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateAsync(
        UpdateUserRequestDto request,
        [FromCurrentUser] CurrentUser currentUser,
        CancellationToken cancellationToken)
    {
        var result = await _userService.UpdateUserAsync(currentUser.UserId, request, cancellationToken);
        return result.ToActionResult(this);
    }

    [Authorize]
    [HttpPut("password")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> ChangePasswordAsync(
        ChangePasswordRequestDto request,
        [FromCurrentUser] CurrentUser currentUser,
        CancellationToken cancellationToken)
    {
        var result = await _userService.ChangePasswordAsync(currentUser.UserId, currentUser.SessionId, request, cancellationToken);
        return result.ToActionResult(this);
    }

    [Authorize(Roles = nameof(UserRole.Admin))]
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<UserResponseDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetUsersAsync(CancellationToken cancellationToken)
    {
        var result = await _userService.GetUsersAsync(cancellationToken);
        return result.ToActionResult(this);
    }

    [Authorize(Roles = nameof(UserRole.Admin))]
    [HttpPut("{id:guid}/role")]
    [ProducesResponseType<UserResponseDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateRoleAsync(
        Guid id,
        UpdateUserRoleRequestDto request,
        [FromCurrentUser] CurrentUser currentUser,
        CancellationToken cancellationToken)
    {
        var result = await _userService.UpdateRoleAsync(currentUser.UserId, id, request, cancellationToken);
        return result.ToActionResult(this);
    }
}
