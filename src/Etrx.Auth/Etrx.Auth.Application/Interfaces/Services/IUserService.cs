using Etrx.Auth.Application.Dtos.Users;
using Etrx.Auth.Domain.Common.Result;

namespace Etrx.Auth.Application.Interfaces.Services;

public interface IUserService
{
    Task<Result<IReadOnlyList<UserResponseDto>>> GetUsersAsync(CancellationToken cancellationToken);
    Task<Result<UserResponseDto>> GetUserAsync(Guid userId, CancellationToken cancellationToken);
    Task<Result<UserResponseDto>> UpdateUserAsync(Guid userId, UpdateUserRequestDto request, CancellationToken cancellationToken);
    Task<Result> ChangePasswordAsync(Guid userId, Guid sessionId, ChangePasswordRequestDto request, CancellationToken cancellationToken);
    Task<Result<UserResponseDto>> UpdateRoleAsync(Guid currentUserId, Guid userId, UpdateUserRoleRequestDto request, CancellationToken cancellationToken);
    Task<Result> EnsureAdminAsync(string email, string password, CancellationToken cancellationToken);
}
