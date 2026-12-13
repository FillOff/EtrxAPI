using Etrx.Core.Application.Services;
using Etrx.Loaders.Codeforces.Application.Interfaces.Services;
using Etrx.Loaders.Codeforces.Application.Options;
using Etrx.Loaders.Codeforces.Application.Services;
using Etrx.Loaders.Codeforces.Application.Services.BackgroundServices;

namespace Etrx.Loaders.Codeforces.Api.Extensions;

public static class ApplicationExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<CodeforcesOptions>(configuration.GetSection(CodeforcesOptions.SectionName));

        services.AddAutoMapper(_ => { }, typeof(CodeforcesService).Assembly, typeof(ProblemsService).Assembly);

        services.AddScoped<ICodeforcesService, CodeforcesService>();
        services.AddScoped<ICodeforcesLoaderService, CodeforcesLoaderService>();

        services.AddHostedService<CodeforcesEvery30MinutesBackgroundService>();
        services.AddHostedService<CodeforcesPerDayBackgroundService>();

        return services;
    }
}
