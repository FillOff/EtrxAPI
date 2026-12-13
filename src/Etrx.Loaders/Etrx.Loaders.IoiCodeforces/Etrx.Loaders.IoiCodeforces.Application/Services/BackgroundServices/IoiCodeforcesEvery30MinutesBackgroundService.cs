using Etrx.Loaders.IoiCodeforces.Application.Interfaces.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Etrx.Loaders.IoiCodeforces.Application.Services.BackgroundServices;

public class IoiCodeforcesEvery30MinutesBackgroundService : LoaderBackgroundService
{
    public IoiCodeforcesEvery30MinutesBackgroundService(
        IServiceScopeFactory serviceScopeFactory,
        ILogger<IoiCodeforcesEvery30MinutesBackgroundService> logger)
        : base(serviceScopeFactory, logger)
    { }

    protected override async Task ProcessAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
    {
        var loaderService = serviceProvider.GetRequiredService<IIoiCodeforcesLoaderService>();

        await loaderService.UpdateContestsAsync();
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
