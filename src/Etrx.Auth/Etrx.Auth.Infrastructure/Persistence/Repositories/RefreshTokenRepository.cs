using Etrx.Auth.Application.Interfaces.Repositories;
using Etrx.Auth.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Etrx.Auth.Infrastructure.Persistence.Repositories;

public class RefreshTokenRepository : BaseRepository<RefreshToken>, IRefreshTokenRepository
{
    public RefreshTokenRepository(ApplicationDbContext dbContext)
        : base(dbContext)
    { }

    public async Task<RefreshToken?> GetByTokenHashAsync(string tokenHash, CancellationToken cancellationToken)
    {
        return await _dbSet
            .AsNoTracking()
            .Include(x => x.User)
            .FirstOrDefaultAsync(x => x.TokenHash == tokenHash, cancellationToken);
    }

    public async Task<bool> TryRotateAsync(
        Guid id,
        string currentTokenHash,
        string newTokenHash,
        string? userAgent,
        string? ipAddress,
        CancellationToken cancellationToken)
    {
        var affected = await _dbSet
            .IgnoreQueryFilters()
            .Where(x => x.Id == id && x.TokenHash == currentTokenHash)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(x => x.TokenHash, newTokenHash)
                .SetProperty(x => x.UserAgent, userAgent)
                .SetProperty(x => x.IpAddress, ipAddress),
                cancellationToken);

        return affected == 1;
    }

    public async Task<IReadOnlyList<RefreshToken>> GetActiveByUserIdAsync(
        Guid userId,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        return await _dbSet
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => x.UserId == userId && x.ExpiresAt > now)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Guid>> GetSessionIdsByUserIdAsync(Guid userId, CancellationToken cancellationToken)
    {
        return await _dbSet
            .IgnoreQueryFilters()
            .Where(x => x.UserId == userId)
            .Select(x => x.SessionId)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> DeleteSessionAsync(Guid userId, Guid sessionId, CancellationToken cancellationToken)
    {
        var affected = await _dbSet
            .IgnoreQueryFilters()
            .Where(x => x.UserId == userId && x.SessionId == sessionId)
            .ExecuteDeleteAsync(cancellationToken);

        return affected > 0;
    }

    public async Task<IReadOnlyList<Guid>> DeleteOtherSessionsAsync(
        Guid userId,
        Guid currentSessionId,
        CancellationToken cancellationToken)
    {
        var query = _dbSet
            .IgnoreQueryFilters()
            .Where(x => x.UserId == userId && x.SessionId != currentSessionId);

        var sessionIds = await query
            .Select(x => x.SessionId)
            .ToListAsync(cancellationToken);

        if (sessionIds.Count > 0)
        {
            await query.ExecuteDeleteAsync(cancellationToken);
        }

        return sessionIds;
    }

    public async Task<IReadOnlyList<Guid>> DeleteAllByUserIdAsync(Guid userId, CancellationToken cancellationToken)
    {
        var sessionIds = await _dbSet
            .IgnoreQueryFilters()
            .Where(x => x.UserId == userId)
            .Select(x => x.SessionId)
            .ToListAsync(cancellationToken);

        if (sessionIds.Count == 0)
        {
            return sessionIds;
        }

        await _dbSet
            .IgnoreQueryFilters()
            .Where(x => x.UserId == userId)
            .ExecuteDeleteAsync(cancellationToken);

        return sessionIds;
    }
}
