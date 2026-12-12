using Etrx.Core.Application.Constants;
using Etrx.Core.Application.Dtos.Settings;
using Etrx.Core.Application.Exceptions;
using Etrx.Core.Application.Exceptions.NotFound;
using Etrx.Core.Application.Interfaces.Repositories;
using Etrx.Core.Application.Interfaces.Services;
using Etrx.Core.Domain.Entities;

namespace Etrx.Core.Application.Services;

public sealed class UserSettingsService : IUserSettingsService
{
    private readonly IUserSettingsRepository _repository;

    public UserSettingsService(IUserSettingsRepository repository)
    {
        _repository = repository;
    }

    public async Task<UserSettingsResponseDto> GetAsync(Guid userId, CancellationToken cancellationToken)
    {
        var settings = await _repository.GetSettingsAsync(userId, cancellationToken);
        var accounts = await _repository.GetAccountsAsync(userId, cancellationToken);
        return ToResponse(settings, accounts);
    }

    public async Task<UserSettingsResponseDto> UpdateAsync(Guid userId, UpdateUserSettingsRequestDto request,
        CancellationToken cancellationToken)
    {
        var settings = new UserSettings
        {
            UserId = userId,
            Language = request.Language,
            Theme = request.Theme,
            UpdatedAt = DateTimeOffset.UtcNow
        };
        await _repository.SaveSettingsAsync(settings, cancellationToken);

        var accounts = await _repository.GetAccountsAsync(userId, cancellationToken);
        return ToResponse(settings, accounts);
    }

    public async Task<UserAccountResponseDto> LinkAccountAsync(Guid userId, string source, LinkUserAccountRequestDto request,
        CancellationToken cancellationToken)
    {
        var normalizedSource = NormalizeSource(source);
        var handle = request.Handle.Trim();

        var currentHandle = await _repository.GetHandleAsync(userId, normalizedSource, cancellationToken);
        var resetProgress = normalizedSource == Sources.Codeforces && currentHandle is not null &&
            !string.Equals(currentHandle, handle, StringComparison.OrdinalIgnoreCase);

        await _repository.SaveAccountAsync(new UserAccount
        {
            UserId = userId,
            Source = normalizedSource,
            Handle = handle,
            LinkedAt = DateTimeOffset.UtcNow
        }, resetProgress, cancellationToken);

        return new UserAccountResponseDto(normalizedSource, handle);
    }

    public async Task UnlinkAccountAsync(Guid userId, string source, CancellationToken cancellationToken)
    {
        var normalizedSource = NormalizeSource(source);
        if (!await _repository.DeleteAccountAsync(userId, normalizedSource, normalizedSource == Sources.Codeforces, cancellationToken))
        {
            throw new NotFoundException("Account is not linked.");
        }
    }

    public async Task<string> GetRequiredHandleAsync(Guid userId, string source, CancellationToken cancellationToken) =>
        await _repository.GetHandleAsync(userId, source, cancellationToken)
            ?? throw new ForbiddenException($"{source} account is not linked.");

    private static string NormalizeSource(string source) =>
        AccountSources.Normalize(source) ?? throw new NotFoundException($"Source '{source}' is not supported.");

    private static UserSettingsResponseDto ToResponse(UserSettings? settings, IEnumerable<UserAccount> accounts) =>
        new(settings?.Language ?? UserSettingsValues.DefaultLanguage,
            settings?.Theme ?? UserSettingsValues.DefaultTheme,
            accounts.OrderBy(a => a.Source).Select(a => new UserAccountResponseDto(a.Source, a.Handle)).ToList());
}
