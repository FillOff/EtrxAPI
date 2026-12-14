using Etrx.Auth.Application.Constants;
using Etrx.Auth.Application.Dtos.Users;
using Etrx.Auth.Application.Extensions;
using Etrx.Auth.Application.Interfaces.Repositories;
using Etrx.Auth.Application.Interfaces.Services;
using Etrx.Auth.Domain.Common.Result;
using Etrx.Auth.Domain.Entities;
using Etrx.Auth.Domain.Enums;

namespace Etrx.Auth.Application.Services;

public class UserService : IUserService
{
    private const string UserNotFoundMessage = "User not found.";

    private readonly IUserRepository _userRepository;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly ITokenRevocationService _tokenRevocationService;
    private readonly IValidationService _validationService;
    private readonly IPasswordHasher _passwordHasher;
    private readonly TimeProvider _timeProvider;

    public UserService(
        IUserRepository userRepository,
        IRefreshTokenRepository refreshTokenRepository,
        ITokenRevocationService tokenRevocationService,
        IValidationService validationService,
        IPasswordHasher passwordHasher,
        TimeProvider timeProvider)
    {
        _userRepository = userRepository;
        _refreshTokenRepository = refreshTokenRepository;
        _tokenRevocationService = tokenRevocationService;
        _validationService = validationService;
        _passwordHasher = passwordHasher;
        _timeProvider = timeProvider;
    }

    public async Task<Result<UserResponseDto>> GetUserAsync(Guid userId, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetWithExternalLoginsAsync(userId, cancellationToken);
        return user is null ? Error.NotFound(UserNotFoundMessage) : ToResponse(user);
    }

    public async Task<Result<UserResponseDto>> UpdateUserAsync(
        Guid userId,
        UpdateUserRequestDto request,
        CancellationToken cancellationToken)
    {
        var validation = await _validationService.ValidateAsync(request, cancellationToken);
        if (validation.IsFailure)
        {
            return validation.Error;
        }

        var user = await _userRepository.GetWithExternalLoginsAsync(userId, cancellationToken);
        if (user is null)
        {
            return Error.NotFound(UserNotFoundMessage);
        }

        var email = request.Email?.NormalizeEmail();

        if (email is null && user.PasswordHash is not null)
        {
            return Error.Validation(
                "Email is required for users with password.",
                new Dictionary<string, string[]> { [nameof(request.Email)] = ["Email is required."] });
        }

        if (email is not null && email != user.Email &&
            await _userRepository.ExistsByEmailAsync(email, cancellationToken))
        {
            return Error.Conflict("User with this email already exists.");
        }

        user.Username = request.Username?.Trim();
        user.Email = email;
        user.UpdatedAt = _timeProvider.GetUtcNow();

        await _userRepository.UpdateAsync(user, cancellationToken);

        return ToResponse(user);
    }

    public async Task<Result> ChangePasswordAsync(
        Guid userId,
        Guid sessionId,
        ChangePasswordRequestDto request,
        CancellationToken cancellationToken)
    {
        var validation = await _validationService.ValidateAsync(request, cancellationToken);
        if (validation.IsFailure)
        {
            return validation.Error;
        }

        var user = await _userRepository.GetByIdAsync(userId, cancellationToken);
        if (user is null)
        {
            return Error.NotFound(UserNotFoundMessage);
        }

        if (user.PasswordHash is not null &&
            (string.IsNullOrEmpty(request.CurrentPassword) || !_passwordHasher.Verify(request.CurrentPassword, user.PasswordHash)))
        {
            return Error.Validation(
                "Current password is incorrect.",
                new Dictionary<string, string[]> { [nameof(request.CurrentPassword)] = ["Current password is incorrect."] });
        }

        if (user.PasswordHash is null && user.Email is null)
        {
            return Error.Validation(
                "Set an email before setting a password.",
                new Dictionary<string, string[]> { ["Email"] = ["Email is required to sign in with password."] });
        }

        user.PasswordHash = _passwordHasher.Hash(request.NewPassword);
        user.UpdatedAt = _timeProvider.GetUtcNow();

        await _userRepository.UpdateAsync(user, cancellationToken);

        var revokedSessionIds = await _refreshTokenRepository.DeleteOtherSessionsAsync(userId, sessionId, cancellationToken);
        await _tokenRevocationService.RevokeSessionsAsync(revokedSessionIds, cancellationToken);

        return Result.Success();
    }

    public async Task<Result<IReadOnlyList<UserResponseDto>>> GetUsersAsync(CancellationToken cancellationToken)
    {
        var users = await _userRepository.GetAllOrderedByNameAsync(cancellationToken);
        IReadOnlyList<UserResponseDto> response = users.Select(ToResponse).ToList();
        return Result<IReadOnlyList<UserResponseDto>>.Success(response);
    }

    public async Task<Result<UserResponseDto>> UpdateRoleAsync(
        Guid currentUserId,
        Guid userId,
        UpdateUserRoleRequestDto request,
        CancellationToken cancellationToken)
    {
        var validation = await _validationService.ValidateAsync(request, cancellationToken);
        if (validation.IsFailure)
        {
            return validation.Error;
        }

        if (currentUserId == userId)
        {
            return Error.Forbidden("You cannot change your own role.");
        }

        var user = await _userRepository.GetWithExternalLoginsAsync(userId, cancellationToken);
        if (user is null)
        {
            return Error.NotFound(UserNotFoundMessage);
        }

        var role = Enum.Parse<UserRole>(request.Role, ignoreCase: true);
        if (user.Role == role)
        {
            return ToResponse(user);
        }

        user.Role = role;
        user.UpdatedAt = _timeProvider.GetUtcNow();

        await _userRepository.UpdateAsync(user, cancellationToken);

        var sessionIds = await _refreshTokenRepository.GetSessionIdsByUserIdAsync(user.Id, cancellationToken);
        await _tokenRevocationService.RevokeSessionsAsync(sessionIds, cancellationToken);

        return ToResponse(user);
    }

    public async Task<Result> EnsureAdminAsync(string email, string password, CancellationToken cancellationToken)
    {
        var normalizedEmail = email.NormalizeEmail();

        if (await _userRepository.ExistsByEmailAsync(normalizedEmail, cancellationToken))
        {
            return Result.Success();
        }

        var validation = await _validationService.ValidateAsync(new AdminCredentialsDto(email, password), cancellationToken);
        if (validation.IsFailure)
        {
            return validation.Error;
        }

        var now = _timeProvider.GetUtcNow();
        var user = new User
        {
            Id = Guid.CreateVersion7(),
            Email = normalizedEmail,
            PasswordHash = _passwordHasher.Hash(password),
            Role = UserRole.Admin,
            CreatedAt = now,
            UpdatedAt = now
        };

        await _userRepository.AddAsync(user, cancellationToken);

        return Result.Success();
    }

    private static UserResponseDto ToResponse(User user) =>
        new(
            user.Id,
            user.Username,
            user.Email,
            user.FirstName,
            user.LastName,
            user.ExternalLogins.FirstOrDefault(x => x.Provider == ExternalLoginProviders.Dl && x.DeletedAt == null)?.ExternalUserId,
            user.Role.ToString(),
            user.CreatedAt.UtcDateTime,
            user.UpdatedAt.UtcDateTime);
}
