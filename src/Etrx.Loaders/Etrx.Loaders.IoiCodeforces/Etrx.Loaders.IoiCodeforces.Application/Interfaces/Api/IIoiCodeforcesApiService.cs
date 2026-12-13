using Etrx.Loaders.IoiCodeforces.Domain.Models.IoiCodeforces;

namespace Etrx.Loaders.IoiCodeforces.Application.Interfaces.Api;

public interface IIoiCodeforcesApiService
{
    Task<List<IoiCodeforcesContest>> GetContestsAsync();
    Task<IoiCodeforcesStandings> GetRanklistRowsByContestIdAsync(int contestId);
}