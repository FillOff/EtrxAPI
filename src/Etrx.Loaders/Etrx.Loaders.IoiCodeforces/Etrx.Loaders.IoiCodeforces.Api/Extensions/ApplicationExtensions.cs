using Etrx.Core.Application.Services;
using Etrx.Loaders.IoiCodeforces.Application.Interfaces.Services;
using Etrx.Loaders.IoiCodeforces.Application.Options;
using Etrx.Loaders.IoiCodeforces.Application.Services;
using Etrx.Loaders.IoiCodeforces.Application.Services.BackgroundServices;

namespace Etrx.Loaders.IoiCodeforces.Api.Extensions;

public static class ApplicationExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<IoiCodeforcesOptions>(configuration.GetSection(IoiCodeforcesOptions.SectionName));

        services.AddAutoMapper(_ => { }, typeof(ProblemsService).Assembly);

        services.AddScoped<IIoiCodeforcesService, IoiCodeforcesService>();
        services.AddScoped<IIoiCodeforcesLoaderService, IoiCodeforcesLoaderService>();

        services.AddHostedService<IoiCodeforcesEvery30MinutesBackgroundService>();
        services.AddHostedService<IoiCodeforcesPerDayBackgroundService>();

        return services;
    }
}
