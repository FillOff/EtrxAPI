using Etrx.Auth.Application.Interfaces.Repositories;
using Etrx.Auth.Domain.Enums;
using Etrx.Auth.Infrastructure.Persistence;
using Etrx.Auth.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Etrx.Auth.Api.Extensions;

public static class PersistenceExtensions
{
    public const string DatabaseConnectionName = "AuthDatabase";

    public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString(DatabaseConnectionName)
            ?? throw new InvalidOperationException($"Connection string '{DatabaseConnectionName}' is not configured.");

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(connectionString, npgsql =>
                npgsql.MapEnum<UserRole>(ApplicationDbContext.UserRoleEnumName)));

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<IUserExternalLoginRepository, UserExternalLoginRepository>();

        return services;
    }
}
