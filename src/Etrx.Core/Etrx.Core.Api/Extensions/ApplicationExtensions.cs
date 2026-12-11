using Etrx.Core.Application.Interfaces.Services;
using Etrx.Core.Application.Options;
using Etrx.Core.Application.Services;
using Etrx.Core.Application.Services.BackgroundServices;
using FluentValidation;
using FluentValidation.AspNetCore;

namespace Etrx.Core.Api.Extensions;

public static class ApplicationExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<CodeforcesOptions>(configuration.GetSection(CodeforcesOptions.SectionName));

        services.AddAutoMapper(_ => { }, typeof(ProblemsService).Assembly);

        services.AddValidatorsFromAssembly(typeof(ProblemsService).Assembly);
        services.AddFluentValidationAutoValidation();

        services.AddScoped<IProblemsService, ProblemsService>();
        services.AddScoped<IContestsService, ContestsService>();
        services.AddScoped<IUsersService, UsersService>();
        services.AddScoped<ISubmissionsService, SubmissionsService>();
        services.AddScoped<IRanklistRowsService, RanklistRowsService>();
        services.AddScoped<ICodeforcesService, CodeforcesService>();
        services.AddScoped<IIoiCodeforcesService, IoiCodeforcesService>();
        services.AddScoped<IUpdateDataService, UpdateDataService>();
        services.AddScoped<ITagService, TagService>();
        services.AddScoped<IProblemProgressService, ProblemProgressService>();
        services.AddScoped<IProblemPreferencesService, ProblemPreferencesService>();

        services.AddHostedService<UpdateDataEvery30MinutesBackgroundService>();
        services.AddHostedService<UpdateDataPerDayBackgroundService>();

        return services;
    }
}
