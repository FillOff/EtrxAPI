using Etrx.Core.Application.Interfaces.Services;
using Etrx.Core.Application.Services;
using FluentValidation;
using FluentValidation.AspNetCore;

namespace Etrx.Core.Api.Extensions;

public static class ApplicationExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddAutoMapper(_ => { }, typeof(ProblemsService).Assembly);

        services.AddValidatorsFromAssembly(typeof(ProblemsService).Assembly);
        services.AddFluentValidationAutoValidation();

        services.AddScoped<IProblemsService, ProblemsService>();
        services.AddScoped<IContestsService, ContestsService>();
        services.AddScoped<IUsersService, UsersService>();
        services.AddScoped<ISubmissionsService, SubmissionsService>();
        services.AddScoped<IRanklistRowsService, RanklistRowsService>();
        services.AddScoped<ITagService, TagService>();
        services.AddScoped<IProblemProgressService, ProblemProgressService>();
        services.AddScoped<IProblemPreferencesService, ProblemPreferencesService>();
        services.AddScoped<IUserSettingsService, UserSettingsService>();
        services.AddScoped<IStudentLinkService, StudentLinkService>();

        return services;
    }
}
