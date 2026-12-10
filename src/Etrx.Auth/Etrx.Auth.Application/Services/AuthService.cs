using Etrx.Auth.Application.Dtos.Auth;
using Etrx.Auth.Application.Interfaces.Repositories;
using Etrx.Auth.Application.Interfaces.Services;
using Etrx.Auth.Application.Options;
using Etrx.Auth.Domain.Common.Result;
using Etrx.Auth.Domain.Entities;
using Etrx.Auth.Domain.Enums;
using Etrx.Auth.Domain.Models;
using Microsoft.Extensions.Options;

namespace Etrx.Auth.Application.Services;

public class AuthService : IAuthService
{
    private const string InvalidCredentialsMessage = "Invalid email or password.";
    private const string InvalidRefreshTokenMessage = "Refresh token is invalid or expired. Sign in again.";

    private readonly IUserRepository _userRepository;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IValidationService _validationService;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtProvider _jwtProvider;
    private readonly IRefreshTokenProvider _refreshTokenProvider;
    private readonly ITokenRevocationService _tokenRevocationService;
    private readonly IClientContext _clientContext;
    private readonly TimeProvider _timeProvider;
    private readonly JwtOptions _jwtOptions;

    public AuthService(
        IUserRepository userRepository,
        IRefreshTokenRepository refreshTokenRepository,
        IValidationService validationService,
        IPasswordHasher passwordHasher,
        IJwtProvider jwtProvider,
        IRefreshTokenProvider refreshTokenProvider,
        ITokenRevocationService tokenRevocationService,
        IClientContext clientContext,
        TimeProvider timeProvider,
        IOptions<JwtOptions> jwtOptions)
    {
        _userRepository = userRepository;
        _refreshTokenRepository = refreshTokenRepository;
        _validationService = validationService;
        _passwordHasher = passwordHasher;
        _jwtProvider = jwtProvider;
        _refreshTokenProvider = refreshTokenProvider;
        _tokenRevocationService = tokenRevocationService;
        _clientContext = clientContext;
        _timeProvider = timeProvider;
        _jwtOptions = jwtOptions.Value;
    }

    public async Task<Result<AuthTokensResponseDto>> RegisterUserAsync(RegisterUserRequestDto request, CancellationToken cancellationToken)
    {
        var validation = await _validationService.ValidateAsync(request, cancellationToken);
        if (validation.IsFailure)
        {
            return validation.Error;
        }

        var email = NormalizeEmail(request.Email);

        if (await _userRepository.ExistsByEmailAsync(email, cancellationToken))
        {
            return Error.Conflict("User with this email already exists.");
        }

        var now = _timeProvider.GetUtcNow();
        var user = new User
        {
            Id = Guid.CreateVersion7(),
            Email = email,
            PasswordHash = _passwordHasher.Hash(request.Password),
            Role = UserRole.User,
            CreatedAt = now,
            UpdatedAt = now
        };

        var (refreshToken, plainRefreshToken) = CreateRefreshToken(user.Id, now);
        user.RefreshTokens.Add(refreshToken);

        await _userRepository.AddAsync(user, cancellationToken);

        return CreateResponse(user, refreshToken, plainRefreshToken);
    }

    public async Task<Result<AuthTokensResponseDto>> LoginUserAsync(LoginUserRequestDto request, CancellationToken cancellationToken)
    {
        var validation = await _validationService.ValidateAsync(request, cancellationToken);
        if (validation.IsFailure)
        {
            return validation.Error;
        }

        var email = NormalizeEmail(request.Email);
        var user = await _userRepository.GetByEmailAsync(email, cancellationToken);

        if (user?.PasswordHash is null || !_passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            return Error.Unauthorized(InvalidCredentialsMessage);
        }

        var now = _timeProvider.GetUtcNow();
        var (refreshToken, plainRefreshToken) = CreateRefreshToken(user.Id, now);

        await _refreshTokenRepository.AddAsync(refreshToken, cancellationToken);

        return CreateResponse(user, refreshToken, plainRefreshToken);
    }

    public async Task<Result<AuthTokensResponseDto>> RefreshTokensAsync(RefreshTokenRequestDto request, CancellationToken cancellationToken)
    {
        var validation = await _validationService.ValidateAsync(request, cancellationToken);
        if (validation.IsFailure)
        {
            return validation.Error;
        }

        var currentHash = _refreshTokenProvider.ComputeHash(request.RefreshToken);
        var stored = await _refreshTokenRepository.GetByTokenHashAsync(currentHash, cancellationToken);

        if (stored is null)
        {
            return Error.Unauthorized(InvalidRefreshTokenMessage);
        }

        if (stored.ExpiresAt <= _timeProvider.GetUtcNow())
        {
            await _refreshTokenRepository.DeleteSessionAsync(stored.UserId, stored.SessionId, cancellationToken);
            return Error.Unauthorized(InvalidRefreshTokenMessage);
        }

        var next = _refreshTokenProvider.Generate();
        var rotated = await _refreshTokenRepository.TryRotateAsync(
            stored.Id,
            currentHash,
            next.Hash,
            _clientContext.UserAgent,
            _clientContext.IpAddress,
            cancellationToken);

        if (!rotated)
        {
            return Error.Unauthorized(InvalidRefreshTokenMessage);
        }

        stored.TokenHash = next.Hash;

        return CreateResponse(stored.User, stored, next.Token);
    }

    public async Task<Result> LogoutAsync(Guid userId, Guid sessionId, CancellationToken cancellationToken)
    {
        await _refreshTokenRepository.DeleteSessionAsync(userId, sessionId, cancellationToken);
        await _tokenRevocationService.RevokeSessionAsync(sessionId, cancellationToken);

        return Result.Success();
    }

    public async Task<Result> LogoutAllAsync(Guid userId, CancellationToken cancellationToken)
    {
        var sessionIds = await _refreshTokenRepository.DeleteAllByUserIdAsync(userId, cancellationToken);
        await _tokenRevocationService.RevokeSessionsAsync(sessionIds, cancellationToken);

        return Result.Success();
    }

    private (RefreshToken Entity, string PlainToken) CreateRefreshToken(Guid userId, DateTimeOffset now)
    {
        var generated = _refreshTokenProvider.Generate();

        var entity = new RefreshToken
        {
            Id = Guid.CreateVersion7(),
            UserId = userId,
            SessionId = Guid.NewGuid(),
            TokenHash = generated.Hash,
            UserAgent = _clientContext.UserAgent,
            IpAddress = _clientContext.IpAddress,
            CreatedAt = now,
            ExpiresAt = now.Add(_jwtOptions.RefreshTokenLifetime)
        };

        return (entity, generated.Token);
    }

    private AuthTokensResponseDto CreateResponse(User user, RefreshToken refreshToken, string plainRefreshToken)
    {
        AccessToken accessToken = _jwtProvider.GenerateAccessToken(user, refreshToken.SessionId);

        return new AuthTokensResponseDto(
            accessToken.Token,
            plainRefreshToken,
            accessToken.ExpiresAt.UtcDateTime,
            refreshToken.ExpiresAt.UtcDateTime);
    }

    private static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();
}
