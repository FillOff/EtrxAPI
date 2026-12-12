using Etrx.Core.Api.Services;
using Etrx.Core.Application.Interfaces.Repositories;
using Etrx.Core.Application.Interfaces.Repositories.UnitOfWork;
using Etrx.Core.Domain.Entities;
using Etrx.Core.Infrastructure.Persistence;
using Etrx.Core.Infrastructure.Persistence.Repositories;
using Etrx.Core.Infrastructure.Persistence.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace Etrx.Core.Api.Extensions;

public static class PersistenceExtensions
{
    public const string DatabaseConnectionName = "CoreDatabase";

    public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString(DatabaseConnectionName)
            ?? throw new InvalidOperationException($"Connection string '{DatabaseConnectionName}' is not configured.");

        services.AddDbContext<ApplicationDbContext>(options =>
            options
                .UseNpgsql(connectionString)
                .UseSnakeCaseNamingConvention());

        services.AddHostedService<DatabaseInitializer>();

        services.AddScoped<IProblemsRepository, ProblemsRepository>();
        services.AddScoped<IUsersRepository, UsersRepository>();
        services.AddScoped<ILadderRepository, LadderRepository>();
        services.AddScoped<IContestsRepository, ContestsRepository>();
        services.AddScoped<IContestTranslationsRepository, ContestTranslationsRepository>();
        services.AddScoped<IProblemTranslationsRepository, ProblemTranslationsRepository>();
        services.AddScoped<ISubmissionsRepository, SubmissionsRepository>();
        services.AddScoped<IRanklistRowsRepository, RanklistRowsRepository>();
        services.AddScoped<IGenericRepository<ProblemResult>, GenericRepository<ProblemResult>>();
        services.AddScoped<ITagRepository, TagRepository>();
        services.AddScoped<IProblemProgressRepository, ProblemProgressRepository>();
        services.AddScoped<IProblemPreferencesRepository, ProblemPreferencesRepository>();
        services.AddScoped<IUserSettingsRepository, UserSettingsRepository>();
        services.AddScoped<ITransactionExecutor, TransactionExecutor>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}
