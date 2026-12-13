namespace Etrx.Loaders.Codeforces.Application.Interfaces.Services;

public interface ICodeforcesLoaderService
{
    Task UpdateContestsAsync();
    Task UpdateProblemsAsync();
    Task UpdateUsersAsync();
    Task UpdateSubmissionsAsync(CancellationToken cancellationToken = default);
    Task UpdateSubmissionsByContestIdAsync(int contestId);
    Task UpdateRanklistRowsByContestIdAsync(int contestId);
}
