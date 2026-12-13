using Etrx.Core.Application.Constants;
using Etrx.Core.Application.Interfaces.Repositories.UnitOfWork;
using Etrx.Loaders.Codeforces.Application.Exceptions.Api;
using Etrx.Loaders.Codeforces.Application.Interfaces.Api;
using Etrx.Loaders.Codeforces.Application.Interfaces.Services;
using Microsoft.Extensions.Logging;

namespace Etrx.Loaders.Codeforces.Application.Services;

public class CodeforcesLoaderService : ICodeforcesLoaderService
{
    private readonly ICodeforcesApiService _codeforcesApiService;
    private readonly ICodeforcesService _codeforcesService;
    private readonly IDlApiService _dlApiService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<CodeforcesLoaderService> _logger;

    public CodeforcesLoaderService(
        ICodeforcesApiService codeforcesApiService,
        ICodeforcesService codeforcesService,
        IDlApiService dlApiService,
        IUnitOfWork unitOfWork,
        ILogger<CodeforcesLoaderService> logger)
    {
        _codeforcesApiService = codeforcesApiService;
        _codeforcesService = codeforcesService;
        _dlApiService = dlApiService;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task UpdateProblemsAsync()
    {
        var result = await _codeforcesApiService.GetCodeforcesProblemsAsync(Languages.Ru);
        await _codeforcesService.PostProblemsFromCodeforcesAsync(result.Problems!, result.ProblemStatistics!, Languages.Ru);

        result = await _codeforcesApiService.GetCodeforcesProblemsAsync(Languages.En);
        await _codeforcesService.PostProblemsFromCodeforcesAsync(result.Problems!, result.ProblemStatistics!, Languages.En);
    }

    public async Task UpdateContestsAsync()
    {
        var codeforcesContests = await _codeforcesApiService.GetCodeforcesContestsAsync(false, Languages.Ru);
        await _codeforcesService.PostContestsFromCodeforcesAsync(codeforcesContests, false, Languages.Ru);

        codeforcesContests = await _codeforcesApiService.GetCodeforcesContestsAsync(true, Languages.Ru);
        await _codeforcesService.PostContestsFromCodeforcesAsync(codeforcesContests, true, Languages.Ru);

        codeforcesContests = await _codeforcesApiService.GetCodeforcesContestsAsync(false, Languages.En);
        await _codeforcesService.PostContestsFromCodeforcesAsync(codeforcesContests, false, Languages.En);

        codeforcesContests = await _codeforcesApiService.GetCodeforcesContestsAsync(true, Languages.En);
        await _codeforcesService.PostContestsFromCodeforcesAsync(codeforcesContests, true, Languages.En);
    }

    public async Task UpdateUsersAsync()
    {
        var dlUsers = await _dlApiService.GetDlUsersAsync();
        foreach (var dlUser in dlUsers)
        {
            var handle = dlUser.Handle;
            var user = await _codeforcesApiService.GetCodeforcesUsersAsync(handle);

            await _codeforcesService.PostUserFromDlCodeforcesAsync(dlUser, user[0]);
            await Task.Delay(2000);
        }
    }

    public async Task UpdateSubmissionsAsync(CancellationToken cancellationToken = default)
    {
        var handles = await _unitOfWork.Users.GetHandlesAsync();
        var failedHandles = 0;
        foreach (var handle in handles)
        {
            cancellationToken.ThrowIfCancellationRequested();
            try
            {
                var submissions = await _codeforcesApiService.GetCodeforcesSubmissionsAsync(handle);
                await _codeforcesService.PostSubmissionsFromCodeforcesAsync(submissions, handle);
            }
            catch (Exception ex) when (ex is ApiException or HttpRequestException or TaskCanceledException
                && !cancellationToken.IsCancellationRequested)
            {
                _logger.LogWarning("Could not import Codeforces submissions for {Handle}", handle);
                failedHandles++;
            }
            await Task.Delay(2000, cancellationToken);
        }
        if (failedHandles > 0)
            throw new HttpRequestException($"Could not import submissions for {failedHandles} participants.");
    }

    public async Task UpdateSubmissionsByContestIdAsync(int contestId)
    {
        var contest = await _unitOfWork.Contests.GetByContestIdAsync(contestId)
            ?? throw new Exception("Contest not found");

        var handles = await _codeforcesApiService.GetCodeforcesContestUsersAsync(await _unitOfWork.Users.GetHandlesAsync(), contestId, contest.Gym);
        foreach (var handle in handles)
        {
            var submissions = await _codeforcesApiService.GetCodeforcesContestSubmissionsAsync(handle, contestId);
            await _codeforcesService.PostSubmissionsFromCodeforcesAsync(submissions, handle);
            await Task.Delay(2000);
        }
    }

    public async Task UpdateRanklistRowsByContestIdAsync(int contestId)
    {
        var contest = await _unitOfWork.Contests.GetByContestIdAsync(contestId)
            ?? throw new Exception("Contest not found");

        var response = await _codeforcesApiService.GetCodeforcesRanklistRowsAsync(await _unitOfWork.Users.GetHandlesAsync(), contestId, contest.Gym);
        if (contest.Gym)
        {
            await _codeforcesService.PostProblemsFromCodeforcesAsync(response.Problems, [], Languages.Ru);
        }
        await _codeforcesService.PostRanklistRowsFromCodeforcesAsync(response);
    }
}
