using Etrx.Core.Domain.Entities;

namespace Etrx.Core.Application.Interfaces.Repositories;

public interface IUserSettingsRepository
{
    Task<UserSettings?> GetSettingsAsync(Guid userId, CancellationToken cancellationToken);
    Task SaveSettingsAsync(UserSettings settings, CancellationToken cancellationToken);
    Task SaveCollapsedFilterPanelsAsync(Guid userId, string collapsedFilterPanels, CancellationToken cancellationToken);
    Task<string?> GetPageFiltersAsync(Guid userId, string page, CancellationToken cancellationToken);
    Task SavePageFiltersAsync(Guid userId, string page, string filtersJson, CancellationToken cancellationToken);
    Task<List<UserAccount>> GetAccountsAsync(Guid userId, CancellationToken cancellationToken);
    Task<string?> GetHandleAsync(Guid userId, string source, CancellationToken cancellationToken);
    Task SaveAccountAsync(UserAccount account, bool resetProgress, CancellationToken cancellationToken);
    Task<bool> DeleteAccountAsync(Guid userId, string source, bool resetProgress, CancellationToken cancellationToken);
}
