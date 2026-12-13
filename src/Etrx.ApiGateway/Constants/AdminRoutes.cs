namespace Etrx.ApiGateway.Constants;

public static class AdminRoutes
{
    public const string AdminRole = "Admin";

    public static bool RequiresAdmin(HttpRequest request)
    {
        var method = request.Method;
        if (HttpMethods.IsGet(method) || HttpMethods.IsHead(method) || HttpMethods.IsOptions(method))
        {
            return false;
        }

        var path = request.Path;
        if (IsPublicRanklistRefresh(request))
        {
            return false;
        }

        if (path.StartsWithSegments("/api/codeforces", StringComparison.OrdinalIgnoreCase) ||
            path.StartsWithSegments("/api/ioiCodeforces", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        if (HttpMethods.IsPut(method) && path.StartsWithSegments("/api/tags", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        return (HttpMethods.IsPost(method) || HttpMethods.IsDelete(method)) &&
               path.StartsWithSegments("/api/users", StringComparison.OrdinalIgnoreCase);
    }

    public static bool IsPublicRanklistRefresh(HttpRequest request)
    {
        if (!HttpMethods.IsPost(request.Method))
        {
            return false;
        }

        var segments = request.Path.Value?.Trim('/').Split('/') ?? [];
        return segments.Length == 4 &&
               segments[0].Equals("api", StringComparison.OrdinalIgnoreCase) &&
               (segments[1].Equals("codeforces", StringComparison.OrdinalIgnoreCase) ||
                segments[1].Equals("ioiCodeforces", StringComparison.OrdinalIgnoreCase)) &&
               segments[2].Equals("ranklistRows", StringComparison.OrdinalIgnoreCase) &&
               int.TryParse(segments[3], out var contestId) && contestId > 0;
    }
}
