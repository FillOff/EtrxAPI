using Etrx.Core.Application.Interfaces.Repositories.UnitOfWork;
using Etrx.Core.Infrastructure.Persistence;
using Etrx.Core.Infrastructure.Persistence.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace Etrx.Loaders.IoiCodeforces.Api.Extensions;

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

        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}
