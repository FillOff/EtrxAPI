using Etrx.Loaders.Codeforces.Application.Interfaces.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Etrx.Loaders.Codeforces.Application.Services.BackgroundServices;

public class CodeforcesEvery30MinutesBackgroundService : LoaderBackgroundService
{
    public CodeforcesEvery30MinutesBackgroundService(
        IServiceScopeFactory serviceScopeFactory,
        ILogger<CodeforcesEvery30MinutesBackgroundService> logger)
        : base(serviceScopeFactory, logger)
    { }

    protected override async Task ProcessAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
    {
        var loaderService = serviceProvider.GetRequiredService<ICodeforcesLoaderService>();

        try
        {
            await loaderService.UpdateContestsAsync();
            await loaderService.UpdateProblemsAsync();
            await loaderService.UpdateUsersAsync();
        }
        finally
        {
            if (!cancellationToken.IsCancellationRequested)
                await loaderService.UpdateSubmissionsAsync(cancellationToken);
        }
    }

    protected override TimeSpan CalculateNextDelay(bool executionSucceeded)
    {
        if (!executionSucceeded)
        {
            return TimeSpan.FromMinutes(5);
        }

        var now = DateTime.Now.AddHours(3);

        var nextRunMinute = (now.Minute / 30 + 1) * 30;
        var nextRunTime = now.Date.AddHours(now.Hour).AddMinutes(nextRunMinute);

        var delay = nextRunTime - now;

        if (delay <= TimeSpan.Zero)
        {
            delay = delay.Add(TimeSpan.FromMinutes(30));
        }

        return delay;
    }
}
