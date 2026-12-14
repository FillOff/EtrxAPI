using Etrx.Auth.Application.Constants;
using Etrx.Auth.Application.Dtos.Auth;
using Etrx.Auth.Application.Extensions;
using Etrx.Auth.Application.Interfaces.Api;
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
    private readonly IUserExternalLoginRepository _externalLoginRepository;
    private readonly IDlApiService _dlApiService;
    private readonly ICoreApiService _coreApiService;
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
        IUserExternalLoginRepository externalLoginRepository,
        IDlApiService dlApiService,
        ICoreApiService coreApiService,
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
        _externalLoginRepository = externalLoginRepository;
        _dlApiService = dlApiService;
        _coreApiService = coreApiService;
        _validationService = validationService;
        _passwordHasher = passwordHasher;
        _jwtProvider = jwtProvider;
        _refreshTokenProvider = refreshTokenProvider;
        _tokenRevocationService = tokenRevocationService;
        _clientContext = clientContext;
        _timeProvider = timeProvider;
        _jwtOptions = jwtOptions.Value;
    }

    public async Task<Result<AuthTokensResponseDto>> LoginUserAsync(LoginUserRequestDto request, CancellationToken cancellationToken)
    {
        var validation = await _validationService.ValidateAsync(request, cancellationToken);
        if (validation.IsFailure)
        {
            return validation.Error;
        }

        var email = request.Email.NormalizeEmail();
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

    public async Task<Result<AuthTokensResponseDto>> LoginWithDlAsync(DlLoginRequestDto request, CancellationToken cancellationToken)
    {
        var validation = await _validationService.ValidateAsync(request, cancellationToken);
        if (validation.IsFailure)
        {
            return validation.Error;
        }

        var sessionId = Uri.UnescapeDataString(request.SessionId.Trim());

        var userInfo = await _dlApiService.GetUserInfoAsync(sessionId, cancellationToken);
        if (userInfo.IsFailure)
        {
            return userInfo.Error;
        }

        var dlId = userInfo.Value.UserId;
        var externalUserId = dlId.ToString();
        var now = _timeProvider.GetUtcNow();

        var externalLogin = await _externalLoginRepository.GetByProviderKeyAsync(
            ExternalLoginProviders.Dl, externalUserId, cancellationToken);

        var userDetails = await _dlApiService.GetUserDetailsAsync(dlId, cancellationToken);
        if (userDetails.IsFailure && externalLogin is null)
        {
            return userDetails.Error;
        }

        var firstName = userDetails.IsSuccess ? NormalizeName(userDetails.Value.FirstName) : null;
        var lastName = userDetails.IsSuccess ? NormalizeName(userDetails.Value.LastName) : null;
        var externalUsername = FormatFullName(lastName, firstName);

        User user;

        if (externalLogin is not null)
        {
            user = externalLogin.User;

            if (userDetails.IsSuccess && (user.FirstName != firstName || user.LastName != lastName))
            {
                user.FirstName = firstName;
                user.LastName = lastName;
                user.UpdatedAt = now;
                externalLogin.ExternalUsername = externalUsername;

                await _userRepository.UpdateAsync(user, cancellationToken);
            }
        }
        else
        {
            var dlEmail = userInfo.Value.Email;
            var email = string.IsNullOrWhiteSpace(dlEmail) ? null : dlEmail.NormalizeEmail();
            if (email is not null && email.Length > AuthLimits.EmailMaxLength)
            {
                email = null;
            }

            if (email is not null && await _userRepository.ExistsByEmailAsync(email, cancellationToken))
            {
                var existingUser = await _userRepository.GetByEmailAsync(email, cancellationToken);
                if (existingUser is null)
                {
                    return Error.Conflict("User with this email already exists.");
                }

                await _externalLoginRepository.AddAsync(new UserExternalLogin
                {
                    Id = Guid.CreateVersion7(),
                    UserId = existingUser.Id,
                    Provider = ExternalLoginProviders.Dl,
                    ExternalUserId = externalUserId,
                    ExternalUsername = externalUsername,
                    LinkedAt = now
                }, cancellationToken);

                existingUser.FirstName = firstName;
                existingUser.LastName = lastName;
                existingUser.UpdatedAt = now;
                await _userRepository.UpdateAsync(existingUser, cancellationToken);

                user = existingUser;
            }
            else
            {
                user = new User
                {
                    Id = Guid.CreateVersion7(),
                    Email = email,
                    FirstName = firstName,
                    LastName = lastName,
                    Role = UserRole.User,
                    CreatedAt = now,
                    UpdatedAt = now
                };

                user.ExternalLogins.Add(new UserExternalLogin
                {
                    Id = Guid.CreateVersion7(),
                    UserId = user.Id,
                    Provider = ExternalLoginProviders.Dl,
                    ExternalUserId = externalUserId,
                    ExternalUsername = externalUsername,
                    LinkedAt = now
                });

                await _userRepository.AddAsync(user, cancellationToken);
            }
        }

        await _coreApiService.LinkDlStudentAsync(user.Id, dlId, user.FirstName, user.LastName, cancellationToken);

        var (refreshToken, plainRefreshToken) = CreateRefreshToken(user.Id, now);
        await _refreshTokenRepository.AddAsync(refreshToken, cancellationToken);

        return CreateResponse(user, refreshToken, plainRefreshToken);
    }

    private static string? NormalizeName(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        var normalized = string.Join(' ', value.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        return normalized.Length > AuthLimits.NameMaxLength ? normalized[..AuthLimits.NameMaxLength] : normalized;
    }

    private static string? FormatFullName(string? lastName, string? firstName)
    {
        var fullName = $"{lastName} {firstName}".Trim();
        return fullName.Length == 0 ? null : fullName;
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

    public async Task<Result<IReadOnlyList<SessionResponseDto>>> GetSessionsAsync(
        Guid userId,
        Guid currentSessionId,
        CancellationToken cancellationToken)
    {
        var tokens = await _refreshTokenRepository.GetActiveByUserIdAsync(userId, _timeProvider.GetUtcNow(), cancellationToken);

        IReadOnlyList<SessionResponseDto> sessions = tokens
            .Select(x => new SessionResponseDto(
                x.SessionId,
                x.UserAgent,
                x.IpAddress,
                x.CreatedAt.UtcDateTime,
                x.ExpiresAt.UtcDateTime,
                x.SessionId == currentSessionId))
            .OrderByDescending(x => x.Current)
            .ThenByDescending(x => x.CreatedAt)
            .ToList();

        return Result<IReadOnlyList<SessionResponseDto>>.Success(sessions);
    }

    public async Task<Result> LogoutSessionAsync(Guid userId, Guid sessionId, CancellationToken cancellationToken)
    {
        if (!await _refreshTokenRepository.DeleteSessionAsync(userId, sessionId, cancellationToken))
        {
            return Error.NotFound("Session not found.");
        }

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
}
