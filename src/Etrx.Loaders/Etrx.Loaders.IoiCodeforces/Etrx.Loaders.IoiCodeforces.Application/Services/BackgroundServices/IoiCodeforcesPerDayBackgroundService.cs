using Etrx.Core.Application.Constants;
using Etrx.Core.Application.Interfaces.Repositories.UnitOfWork;
using Etrx.Loaders.IoiCodeforces.Application.Interfaces.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Etrx.Loaders.IoiCodeforces.Application.Services.BackgroundServices;

public class IoiCodeforcesPerDayBackgroundService : LoaderBackgroundService
{
    public IoiCodeforcesPerDayBackgroundService(
        IServiceScopeFactory serviceScopeFactory,
        ILogger<IoiCodeforcesPerDayBackgroundService> logger)
        : base(serviceScopeFactory, logger)
    { }

    private const int MaxSyncAttempts = 5;

    protected override async Task ProcessAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
    {
        var loaderService = serviceProvider.GetRequiredService<IIoiCodeforcesLoaderService>();
        var unitOfWork = serviceProvider.GetRequiredService<IUnitOfWork>();

        var last10Contests = await unitOfWork.Contests.GetLast10Async();

        foreach (var contest in last10Contests.Where(contest => contest.Source == Sources.Ioi))
        {
            try
            {
                await loaderService.UpdateRanklistRowsByContestIdAsync(contest.ContestId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update contest {ContestId}, skipping it", contest.ContestId);

                await unitOfWork.Contests.IncrementSyncAttemptsAsync(contest.ContestId);

                if (contest.SyncAttempts + 1 > MaxSyncAttempts)
                {
                    _logger.LogWarning(
                        "Contest {ContestId} failed {MaxSyncAttempts} times, marking it as loaded and never retrying it",
                        contest.ContestId, MaxSyncAttempts);

                    await unitOfWork.Contests.MarkAsLoadedAsync(contest.ContestId);
                }
            }

            await Task.Delay(2000, cancellationToken);
        }
    }

    protected override TimeSpan CalculateNextDelay(bool executionSucceeded) 
    {
        if (executionSucceeded)
        {
            var now = DateTime.Now.AddHours(3);

            var nextRun = now.Date.AddHours(3);
            if (now > nextRun)
            {
                nextRun = nextRun.AddDays(1);
            }
            return nextRun - now;
        }

        return TimeSpan.FromMinutes(30);
    }
}
