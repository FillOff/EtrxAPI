namespace Etrx.Core.Application.Constants;

public static class UserSettingsValues
{
    public const string DefaultLanguage = "ru";
    public const string DefaultTheme = "system";
    public const int MaxValueLength = 16;

    public static readonly IReadOnlySet<string> Languages = new HashSet<string>(StringComparer.Ordinal) { "ru", "en" };
    public static readonly IReadOnlySet<string> Themes = new HashSet<string>(StringComparer.Ordinal) { "light", "dark", "system" };
}
