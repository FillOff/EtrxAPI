using Etrx.Core.Domain.Models.IoiCodeforces;

namespace Etrx.Core.Application.Interfaces.Services;

public interface IIoiCodeforcesService
{
    Task PostContestsAsync(List<IoiCodeforcesContest> contests, string languageCode);
    Task PostRanklistRowsAsync(int contestId, IoiCodeforcesStandings standings);
}
