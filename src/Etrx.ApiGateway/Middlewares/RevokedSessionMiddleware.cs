using System.Text;
using Etrx.ApiGateway.Constants;
using Etrx.ApiGateway.Options;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Etrx.ApiGateway.Middlewares;

public class RevokedSessionMiddleware
{
    private const string BearerPrefix = "Bearer ";

    private readonly RequestDelegate _next;
    private readonly IDistributedCache _cache;
    private readonly TokenValidationParameters _validationParameters;
    private readonly JsonWebTokenHandler _tokenHandler = new();

    public RevokedSessionMiddleware(RequestDelegate next, IDistributedCache cache, IOptions<JwtOptions> jwtOptions)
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
        var sessionId = await GetValidSessionIdAsync(context.Request);

        if (sessionId is { } id &&
            await _cache.GetStringAsync(AuthCacheKeys.RevokedSession(id), context.RequestAborted) is not null)
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new
            {
                title = "Session has been revoked.",
                status = StatusCodes.Status401Unauthorized
            }, context.RequestAborted);
            return;
        }

        await _next(context);
    }

    private async Task<Guid?> GetValidSessionIdAsync(HttpRequest request)
    {
        var header = request.Headers.Authorization.ToString();
        if (!header.StartsWith(BearerPrefix, StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        var token = header[BearerPrefix.Length..].Trim();
        if (token.Length == 0)
        {
            return null;
        }

        var result = await _tokenHandler.ValidateTokenAsync(token, _validationParameters);
        if (!result.IsValid ||
            !result.Claims.TryGetValue(AuthClaimTypes.SessionId, out var sid) ||
            !Guid.TryParse(sid?.ToString(), out var sessionId))
        {
            return null;
        }

        return sessionId;
    }
}
