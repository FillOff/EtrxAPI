using Etrx.Auth.Application.Constants;
using Etrx.Auth.Application.Interfaces.Services;
using Etrx.Auth.Application.Options;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Options;

namespace Etrx.Auth.Infrastructure.Caching;

public class TokenRevocationService : ITokenRevocationService
{
    private const string RevokedMarker = "1";

    private readonly IDistributedCache _cache;
    private readonly DistributedCacheEntryOptions _entryOptions;

    public TokenRevocationService(IDistributedCache cache, IOptions<JwtOptions> jwtOptions)
    {
        _cache = cache;

        var options = jwtOptions.Value;
        _entryOptions = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = options.AccessTokenLifetime + options.ClockSkew
        };
    }

    public Task RevokeSessionAsync(Guid sessionId, CancellationToken cancellationToken) =>
        _cache.SetStringAsync(AuthCacheKeys.RevokedSession(sessionId), RevokedMarker, _entryOptions, cancellationToken);

    public async Task RevokeSessionsAsync(IEnumerable<Guid> sessionIds, CancellationToken cancellationToken)
    {
        foreach (var sessionId in sessionIds)
        {
            await RevokeSessionAsync(sessionId, cancellationToken);
        }
    }

    public async Task<bool> IsSessionRevokedAsync(Guid sessionId, CancellationToken cancellationToken) =>
        await _cache.GetStringAsync(AuthCacheKeys.RevokedSession(sessionId), cancellationToken) is not null;
}
