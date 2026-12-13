using Etrx.Auth.Application.Interfaces.Services;
using Etrx.Auth.Infrastructure.Caching;

namespace Etrx.Auth.Api.Extensions;

public static class CachingExtensions
{
    public const string RedisConnectionName = "Redis";

    public static IServiceCollection AddRedisCache(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString(RedisConnectionName)
            ?? throw new InvalidOperationException($"Connection string '{RedisConnectionName}' is not configured.");

        services.AddStackExchangeRedisCache(options => options.Configuration = connectionString);
        services.AddSingleton<ITokenRevocationService, TokenRevocationService>();

        return services;
    }
}
