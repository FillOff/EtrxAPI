using Etrx.Auth.Domain.Entities;

namespace Etrx.Auth.Application.Interfaces.Repositories;

public interface IRefreshTokenRepository : IBaseRepository<RefreshToken>
{
    Task<RefreshToken?> GetByTokenHashAsync(string tokenHash, CancellationToken cancellationToken);

    Task<bool> TryRotateAsync(
        Guid id,
        string currentTokenHash,
        string newTokenHash,
        string? userAgent,
        string? ipAddress,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<RefreshToken>> GetActiveByUserIdAsync(Guid userId, DateTimeOffset now, CancellationToken cancellationToken);
    Task<IReadOnlyList<Guid>> GetSessionIdsByUserIdAsync(Guid userId, CancellationToken cancellationToken);
    Task<bool> DeleteSessionAsync(Guid userId, Guid sessionId, CancellationToken cancellationToken);
    Task<IReadOnlyList<Guid>> DeleteOtherSessionsAsync(Guid userId, Guid currentSessionId, CancellationToken cancellationToken);
    Task<IReadOnlyList<Guid>> DeleteAllByUserIdAsync(Guid userId, CancellationToken cancellationToken);
}
