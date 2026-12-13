using Etrx.Core.Application.Constants;
using Etrx.Core.Application.Interfaces.Repositories;
using Etrx.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Etrx.Core.Infrastructure.Persistence.Repositories;

public sealed class UserSettingsRepository : IUserSettingsRepository
{
    private readonly ApplicationDbContext _db;

    public UserSettingsRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    public Task<UserSettings?> GetSettingsAsync(Guid userId, CancellationToken cancellationToken) =>
        _db.UserSettings.AsNoTracking().SingleOrDefaultAsync(s => s.UserId == userId, cancellationToken);

    public async Task SaveSettingsAsync(UserSettings settings, CancellationToken cancellationToken)
    {
        var query = _db.UserSettings.Where(s => s.UserId == settings.UserId);
        Task<int> UpdateAsync() => query.ExecuteUpdateAsync(set => set
            .SetProperty(s => s.Language, settings.Language)
            .SetProperty(s => s.Theme, settings.Theme)
            .SetProperty(s => s.UpdatedAt, settings.UpdatedAt), cancellationToken);

        if (await UpdateAsync() != 0)
        {
            return;
        }

        _db.UserSettings.Add(settings);
        try
        {
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            _db.Entry(settings).State = EntityState.Detached;
            await UpdateAsync();
        }
    }

    public async Task SaveCollapsedFilterPanelsAsync(Guid userId, string collapsedFilterPanels, CancellationToken cancellationToken)
    {
        var query = _db.UserSettings.Where(s => s.UserId == userId);
        Task<int> UpdateAsync() => query.ExecuteUpdateAsync(set => set
            .SetProperty(s => s.CollapsedFilterPanels, collapsedFilterPanels)
            .SetProperty(s => s.UpdatedAt, DateTimeOffset.UtcNow), cancellationToken);

        if (await UpdateAsync() != 0)
        {
            return;
        }

        var settings = new UserSettings
        {
            UserId = userId,
            Language = UserSettingsValues.DefaultLanguage,
            Theme = UserSettingsValues.DefaultTheme,
            CollapsedFilterPanels = collapsedFilterPanels,
            UpdatedAt = DateTimeOffset.UtcNow
        };
        _db.UserSettings.Add(settings);
        try
        {
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            _db.Entry(settings).State = EntityState.Detached;
            await UpdateAsync();
        }
    }

    public Task<string?> GetPageFiltersAsync(Guid userId, string page, CancellationToken cancellationToken) =>
        _db.UserPageFilters.AsNoTracking()
            .Where(f => f.UserId == userId && f.Page == page)
            .Select(f => f.FiltersJson)
            .SingleOrDefaultAsync(cancellationToken);

    public async Task SavePageFiltersAsync(Guid userId, string page, string filtersJson, CancellationToken cancellationToken)
    {
        var now = DateTimeOffset.UtcNow;
        var query = _db.UserPageFilters.Where(f => f.UserId == userId && f.Page == page);
        Task<int> UpdateAsync() => query.ExecuteUpdateAsync(set => set
            .SetProperty(f => f.FiltersJson, filtersJson)
            .SetProperty(f => f.UpdatedAt, now), cancellationToken);

        if (await UpdateAsync() != 0)
        {
            return;
        }

        var filters = new UserPageFilters { UserId = userId, Page = page, FiltersJson = filtersJson, UpdatedAt = now };
        _db.UserPageFilters.Add(filters);
        try
        {
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            _db.Entry(filters).State = EntityState.Detached;
            await UpdateAsync();
        }
    }

    public Task<List<UserAccount>> GetAccountsAsync(Guid userId, CancellationToken cancellationToken) =>
        _db.UserAccounts.AsNoTracking().Where(a => a.UserId == userId).ToListAsync(cancellationToken);

    public Task<string?> GetHandleAsync(Guid userId, string source, CancellationToken cancellationToken) =>
        _db.UserAccounts.AsNoTracking()
            .Where(a => a.UserId == userId && a.Source == source)
            .Select(a => a.Handle)
            .SingleOrDefaultAsync(cancellationToken);

    public async Task SaveAccountAsync(UserAccount account, bool resetProgress, CancellationToken cancellationToken)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);

        var updated = await _db.UserAccounts
            .Where(a => a.UserId == account.UserId && a.Source == account.Source)
            .ExecuteUpdateAsync(set => set
                .SetProperty(a => a.Handle, account.Handle)
                .SetProperty(a => a.LinkedAt, account.LinkedAt), cancellationToken);

        if (updated == 0)
        {
            _db.UserAccounts.Add(account);
            await _db.SaveChangesAsync(cancellationToken);
            _db.Entry(account).State = EntityState.Detached;
        }

        if (resetProgress)
        {
            await ResetProgressAsync(account.UserId, cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);
    }

    public async Task<bool> DeleteAccountAsync(Guid userId, string source, bool resetProgress, CancellationToken cancellationToken)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);

        var deleted = await _db.UserAccounts
            .Where(a => a.UserId == userId && a.Source == source)
            .ExecuteDeleteAsync(cancellationToken);

        if (deleted != 0 && resetProgress)
        {
            await ResetProgressAsync(userId, cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);
        return deleted != 0;
    }

    private async Task ResetProgressAsync(Guid userId, CancellationToken cancellationToken)
    {
        await _db.UserProblemProgress.Where(p => p.UserId == userId).ExecuteDeleteAsync(cancellationToken);
        await _db.UserProblemSync.Where(p => p.UserId == userId).ExecuteDeleteAsync(cancellationToken);
    }
}
