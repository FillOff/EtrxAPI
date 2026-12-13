using Etrx.Auth.Application.Dtos.Auth;
using Etrx.Auth.Domain.Common.Result;

namespace Etrx.Auth.Application.Interfaces.Services;

public interface IAuthService
{
    Task<Result<AuthTokensResponseDto>> RegisterUserAsync(RegisterUserRequestDto request, CancellationToken cancellationToken);
    Task<Result<AuthTokensResponseDto>> LoginUserAsync(LoginUserRequestDto request, CancellationToken cancellationToken);
    Task<Result<AuthTokensResponseDto>> LoginWithDlAsync(DlLoginRequestDto request, CancellationToken cancellationToken);
    Task<Result<AuthTokensResponseDto>> RefreshTokensAsync(RefreshTokenRequestDto request, CancellationToken cancellationToken);
    Task<Result> LogoutAsync(Guid userId, Guid sessionId, CancellationToken cancellationToken);
    Task<Result<IReadOnlyList<SessionResponseDto>>> GetSessionsAsync(Guid userId, Guid currentSessionId, CancellationToken cancellationToken);
    Task<Result> LogoutSessionAsync(Guid userId, Guid sessionId, CancellationToken cancellationToken);
    Task<Result> LogoutAllAsync(Guid userId, CancellationToken cancellationToken);
}
