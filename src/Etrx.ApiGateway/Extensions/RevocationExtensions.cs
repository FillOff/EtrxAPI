using System.Text;
using Etrx.ApiGateway.Options;

namespace Etrx.ApiGateway.Extensions;

public static class RevocationExtensions
{
    public const string RedisConnectionName = "Redis";

    public static IServiceCollection AddSessionRevocation(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.SectionName))
            .Validate(o => !string.IsNullOrWhiteSpace(o.Issuer), "Jwt:Issuer is required.")
            .Validate(o => !string.IsNullOrWhiteSpace(o.Audience), "Jwt:Audience is required.")
            .Validate(o => Encoding.UTF8.GetByteCount(o.SigningKey) >= JwtOptions.MinimumSigningKeyBytes,
                $"Jwt:SigningKey must be at least {JwtOptions.MinimumSigningKeyBytes} bytes.")
            .ValidateOnStart();

        var connectionString = configuration.GetConnectionString(RedisConnectionName)
            ?? throw new InvalidOperationException($"Connection string '{RedisConnectionName}' is not configured.");

        services.AddStackExchangeRedisCache(options => options.Configuration = connectionString);

        return services;
    }
}
