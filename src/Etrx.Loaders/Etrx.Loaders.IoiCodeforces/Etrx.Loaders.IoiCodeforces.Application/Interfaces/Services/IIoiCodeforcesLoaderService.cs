namespace Etrx.Loaders.IoiCodeforces.Application.Interfaces.Services;

public interface IIoiCodeforcesLoaderService
{
    Task UpdateContestsAsync();
    Task UpdateRanklistRowsByContestIdAsync(int contestId);
}
