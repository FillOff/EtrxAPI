namespace Etrx.Core.Application.Constants;

public static class UserSettingsValues
{
    public const string DefaultLanguage = "ru";
    public const string DefaultTheme = "system";
    public const int MaxValueLength = 16;
    public const int MaxFilterPanelsLength = 128;

    public static readonly IReadOnlySet<string> Languages = new HashSet<string>(StringComparer.Ordinal) { "ru", "en" };
    public static readonly IReadOnlySet<string> Themes = new HashSet<string>(StringComparer.Ordinal) { "light", "dark", "system" };
    public const int MaxPageFilters = 32;
    public const int MaxPageFilterKeyLength = 64;
    public static readonly IReadOnlySet<string> FilterPages = new HashSet<string>(StringComparer.Ordinal) { "contests", "protocol", "results", "users", "ranklist" };
    public static readonly IReadOnlySet<string> FilterPanelPages = new HashSet<string>(StringComparer.Ordinal) { "problems", "ladder", "protocol", "contests", "results" };
}
