namespace Etrx.Core.Application.Constants;

public static class AccountSources
{
    public static readonly IReadOnlySet<string> Allowed = new HashSet<string>(StringComparer.Ordinal) { Sources.Codeforces };

    public static string? Normalize(string? source)
    {
        var normalized = source?.Trim().ToUpperInvariant();
        return normalized is not null && Allowed.Contains(normalized) ? normalized : null;
    }
}
