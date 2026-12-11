using Etrx.Core.Domain.Models.IoiCodeforces;

namespace Etrx.Core.Application.Interfaces.Api;

public interface IIoiCodeforcesApiService
{
    Task<List<IoiCodeforcesContest>> GetContestsAsync();
    Task<IoiCodeforcesStandings> GetRanklistRowsByContestIdAsync(int contestId);
}