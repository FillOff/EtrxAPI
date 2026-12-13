namespace Etrx.Core.Application.Dtos.Settings;

public record UserSettingsResponseDto(string Language, string Theme, IReadOnlyList<UserAccountResponseDto> Accounts,
    IReadOnlyList<string> CollapsedFilterPanels);
