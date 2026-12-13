using Etrx.Loaders.IoiCodeforces.Domain.Models.IoiCodeforces;

namespace Etrx.Loaders.IoiCodeforces.Application.Interfaces.Services;

public interface IIoiCodeforcesService
{
    Task PostContestsAsync(List<IoiCodeforcesContest> contests, string languageCode);
    Task PostRanklistRowsAsync(int contestId, IoiCodeforcesStandings standings);
}
