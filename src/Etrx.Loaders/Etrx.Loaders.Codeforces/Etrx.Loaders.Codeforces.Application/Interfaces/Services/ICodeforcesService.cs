using Etrx.Loaders.Codeforces.Domain.Models.Codeforces;
using Etrx.Loaders.Codeforces.Domain.Models.Dl;

namespace Etrx.Loaders.Codeforces.Application.Interfaces.Services;

public interface ICodeforcesService
{
    Task PostUserFromDlCodeforcesAsync(DlUser dlUser, CodeforcesUser cfUser);
    Task PostProblemsFromCodeforcesAsync(List<CodeforcesProblem> problems, List<CodeforcesProblemStatistics> problemStatistics, string languageCode);
    Task PostContestsFromCodeforcesAsync(List<CodeforcesContest> contests, bool gym, string languageCode);
    Task PostSubmissionsFromCodeforcesAsync(List<CodeforcesSubmission> submissions, string handle);
    Task PostRanklistRowsFromCodeforcesAsync(CodeforcesContestStanding contestStanding);
}