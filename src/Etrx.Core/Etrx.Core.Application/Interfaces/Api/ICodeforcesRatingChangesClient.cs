namespace Etrx.Core.Application.Interfaces.Api;

public interface ICodeforcesRatingChangesClient
{
    Task<IReadOnlyDictionary<string, int>> GetRatingChangesAsync(int contestId,
        CancellationToken cancellationToken = default);
}
