using System.Text;
using Etrx.ApiGateway.Constants;
using Etrx.ApiGateway.Options;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Etrx.ApiGateway.Middlewares;

public class GatewayAuthMiddleware
{
    private const string BearerPrefix = "Bearer ";

    private readonly RequestDelegate _next;
    private readonly IDistributedCache _cache;
    private readonly TokenValidationParameters _validationParameters;
    private readonly JsonWebTokenHandler _tokenHandler = new();

    public GatewayAuthMiddleware(RequestDelegate next, IDistributedCache cache, IOptions<JwtOptions> jwtOptions)
    {
        _next = next;
        _cache = cache;

        var jwt = jwtOptions.Value;
        _validationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt.Issuer,
            ValidateAudience = true,
            ValidAudience = jwt.Audience,
            ValidateLifetime = true,
            RequireExpirationTime = true,
            ValidateIssuerSigningKey = true,
            RequireSignedTokens = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.SigningKey)),
            ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
            ClockSkew = jwt.ClockSkew
        };
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var request = context.Request;
        request.Headers.Remove(UserHeaders.UserId);

        var token = await ValidateTokenAsync(request);

        if (token is { SessionId: { } sessionId } &&
            await _cache.GetStringAsync(AuthCacheKeys.RevokedSession(sessionId), context.RequestAborted) is not null)
        {
            await WriteProblemAsync(context, StatusCodes.Status401Unauthorized, "Session has been revoked.");
            return;
        }

        if (token is not null)
        {
            request.Headers[UserHeaders.UserId] = token.UserId.ToString();
        }

        if (AdminRoutes.RequiresAdmin(request))
        {
            if (token is null)
            {
                await WriteProblemAsync(context, StatusCodes.Status401Unauthorized, "Authentication is required.");
                return;
            }

            if (!token.Roles.Contains(AdminRoutes.AdminRole, StringComparer.OrdinalIgnoreCase))
            {
                await WriteProblemAsync(context, StatusCodes.Status403Forbidden, "Administrator role is required.");
                return;
            }
        }

        await _next(context);
    }

    private sealed record ValidatedToken(Guid UserId, Guid? SessionId, IReadOnlyList<string> Roles);

    private async Task<ValidatedToken?> ValidateTokenAsync(HttpRequest request)
    {
        var header = request.Headers.Authorization.ToString();
        if (!header.StartsWith(BearerPrefix, StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        var raw = header[BearerPrefix.Length..].Trim();
        if (raw.Length == 0)
        {
            return null;
        }

        var result = await _tokenHandler.ValidateTokenAsync(raw, _validationParameters);
        if (!result.IsValid ||
            !result.Claims.TryGetValue(AuthClaimTypes.UserId, out var sub) ||
            !Guid.TryParse(sub?.ToString(), out var userId))
        {
            return null;
        }

        Guid? sessionId = result.Claims.TryGetValue(AuthClaimTypes.SessionId, out var sid) &&
                          Guid.TryParse(sid?.ToString(), out var parsedSid)
            ? parsedSid
            : null;

        var roles = result.ClaimsIdentity.Claims
            .Where(c => c.Type == AuthClaimTypes.Role)
            .Select(c => c.Value)
            .ToList();

        return new ValidatedToken(userId, sessionId, roles);
    }

    private static Task WriteProblemAsync(HttpContext context, int statusCode, string title)
    {
        context.Response.StatusCode = statusCode;
        return context.Response.WriteAsJsonAsync(new { title, status = statusCode }, context.RequestAborted);
    }
}
