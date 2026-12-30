namespace Etrx.Core.Application.Constants;

public static class LadderPreferenceKeys
{
    public static readonly IReadOnlySet<string> Allowed = new HashSet<string>(StringComparer.Ordinal)
    {
        "division", "difficulty", "rating", "tags", "onlyTags", "tagMode"
    };
}
