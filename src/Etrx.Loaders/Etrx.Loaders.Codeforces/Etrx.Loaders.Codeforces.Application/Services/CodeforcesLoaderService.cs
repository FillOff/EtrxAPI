using Etrx.Core.Application.Constants;
using Etrx.Core.Application.Interfaces.Repositories.UnitOfWork;
using Etrx.Loaders.Codeforces.Application.Exceptions.Api;
using Etrx.Loaders.Codeforces.Application.Interfaces.Api;
using Etrx.Loaders.Codeforces.Application.Interfaces.Services;
using Etrx.Loaders.Codeforces.Domain.Models.Codeforces;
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
        // First resolve *stored* handles; DL may already have replaced its old nickname.
        await ReconcileStoredHandlesAsync();

        var dlUsers = await _dlApiService.GetDlUsersAsync();
        foreach (var dlUser in dlUsers)
        {
            if (string.IsNullOrWhiteSpace(dlUser.Handle))
                continue;
            try
            {
                var user = await _codeforcesApiService.GetCodeforcesUsersAsync(dlUser.Handle);
                if (user.Count != 1)
                    throw new InvalidOperationException("Unexpected Codeforces user.info response.");
                await _codeforcesService.PostUserFromDlCodeforcesAsync(dlUser, user[0]);
            }
            catch (Exception ex) when (ex is ApiException or HttpRequestException or InvalidOperationException)
            {
                _logger.LogWarning("Could not sync CF identity {Handle}: {Error}", dlUser.Handle, ex.Message);
            }
            await Task.Delay(2000);
        }
    }

    private async Task ReconcileStoredHandlesAsync()
    {
        var handles = (await _unitOfWork.Users.GetHandlesAsync())
            .Where(h => !string.IsNullOrWhiteSpace(h)).Distinct(StringComparer.Ordinal).ToArray();
        var resolved = new List<(string Requested, CodeforcesUser Account)>();

        // user.info guarantees positional correspondence between requested handles and results.
        // Chunk requests to stay well below URI and API limits; isolate invalid handles.
        foreach (var batch in handles.Chunk(100))
        {
            try
            {
                var result = await _codeforcesApiService.GetCodeforcesUsersAsync(string.Join(";", batch));
                if (result.Count != batch.Length)
                    throw new InvalidOperationException("Unexpected Codeforces user.info response count.");
                resolved.AddRange(batch.Zip(result, (handle, account) => (handle, account)));
            }
            catch (Exception ex) when (ex is ApiException or HttpRequestException or InvalidOperationException)
            {
                _logger.LogWarning("CF handle batch could not be resolved; checking individually.");
                foreach (var handle in batch)
                {
                    await Task.Delay(2000);
                    try
                    {
                        var result = await _codeforcesApiService.GetCodeforcesUsersAsync(handle);
                        if (result.Count == 1)
                            resolved.Add((handle, result[0]));
                    }
                    catch (Exception single) when (single is ApiException or HttpRequestException)
                    {
                        _logger.LogWarning("CF could not verify handle {Handle}; leaving it unchanged.", handle);
                    }
                }
            }
            await Task.Delay(2000);
        }

        foreach (var group in resolved.Where(r => !string.IsNullOrWhiteSpace(r.Account.Handle))
                     .GroupBy(r => r.Account.Handle, StringComparer.OrdinalIgnoreCase))
        {
            var account = group.First().Account;
            if (account.RegistrationTimeSeconds <= 0 ||
                group.Any(r => r.Account.RegistrationTimeSeconds != account.RegistrationTimeSeconds))
            {
                _logger.LogWarning("CF returned inconsistent identity for {Handle}; leaving it unchanged.", group.Key);
                continue;
            }
            if (group.Count() == 1 && group.First().Requested == account.Handle)
                continue;

            try
            {
                await _unitOfWork.Users.ReconcileCodeforcesHandlesAsync(
                    account.Handle, account.RegistrationTimeSeconds, group.Select(r => r.Requested).ToArray());
                _logger.LogInformation("Reconciled Codeforces handle {Handle} from {Count} stored nicknames.",
                    account.Handle, group.Count());
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning("Skipped conflicting CF identity {Handle}: {Error}", account.Handle, ex.Message);
            }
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

        var handles = await _codeforcesApiService.GetCodeforcesContestUsersAsync(await _unitOfWork.Users.GetHandlesAsync(), contestId, contest.Gym, await _unitOfWork.Users.GetCodeforcesAliasesAsync());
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

        var response = await _codeforcesApiService.GetCodeforcesRanklistRowsAsync(await _unitOfWork.Users.GetHandlesAsync(), contestId, contest.Gym, await _unitOfWork.Users.GetCodeforcesAliasesAsync());
        if (contest.Gym)
        {
            await _codeforcesService.PostProblemsFromCodeforcesAsync(response.Problems, [], Languages.Ru);
        }
        await _codeforcesService.PostRanklistRowsFromCodeforcesAsync(response);
    }
}
