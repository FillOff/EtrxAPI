using Etrx.Core.Application.Dtos.Settings;

namespace Etrx.Core.Application.Interfaces.Services;

public interface IUserSettingsService
{
    Task<UserSettingsResponseDto> GetAsync(Guid userId, CancellationToken cancellationToken);
    Task<UserSettingsResponseDto> UpdateAsync(Guid userId, UpdateUserSettingsRequestDto request, CancellationToken cancellationToken);
    Task<UserSettingsResponseDto> SetFilterPanelAsync(Guid userId, string page, UpdateFilterPanelRequestDto request, CancellationToken cancellationToken);
    Task<PageFiltersDto> GetPageFiltersAsync(Guid userId, string page, CancellationToken cancellationToken);
    Task SavePageFiltersAsync(Guid userId, string page, PageFiltersDto request, CancellationToken cancellationToken);
    Task<UserAccountResponseDto> LinkAccountAsync(Guid userId, string source, LinkUserAccountRequestDto request, CancellationToken cancellationToken);
    Task UnlinkAccountAsync(Guid userId, string source, CancellationToken cancellationToken);
    Task<string> GetRequiredHandleAsync(Guid userId, string source, CancellationToken cancellationToken);
}
