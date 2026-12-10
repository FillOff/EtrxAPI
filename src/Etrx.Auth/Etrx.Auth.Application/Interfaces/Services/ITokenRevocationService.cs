namespace Etrx.Auth.Application.Interfaces.Services;

public interface ITokenRevocationService
{
    Task RevokeSessionAsync(Guid sessionId, CancellationToken cancellationToken);
    Task RevokeSessionsAsync(IEnumerable<Guid> sessionIds, CancellationToken cancellationToken);
    Task<bool> IsSessionRevokedAsync(Guid sessionId, CancellationToken cancellationToken);
}
