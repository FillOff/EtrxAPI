using System.Text;
using Etrx.Auth.Application.Constants;
using Etrx.Auth.Application.Interfaces.Services;
using Etrx.Auth.Application.Options;
using Etrx.Auth.Api.Services;
using Etrx.Auth.Infrastructure.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Etrx.Auth.Api.Extensions;

public static class AuthExtensions
{
    public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.SectionName))
            .Validate(o => !string.IsNullOrWhiteSpace(o.Issuer), "Jwt:Issuer is required.")
            .Validate(o => !string.IsNullOrWhiteSpace(o.Audience), "Jwt:Audience is required.")
            .Validate(o => Encoding.UTF8.GetByteCount(o.SigningKey) >= JwtOptions.MinimumSigningKeyBytes,
                $"Jwt:SigningKey must be at least {JwtOptions.MinimumSigningKeyBytes} bytes.")
            .Validate(o => o.AccessTokenMinutes is > 0 and <= 60, "Jwt:AccessTokenMinutes must be between 1 and 60.")
            .Validate(o => o.RefreshTokenDays is > 0 and <= 90, "Jwt:RefreshTokenDays must be between 1 and 90.")
            .Validate(o => o.ClockSkewSeconds is >= 0 and <= 300, "Jwt:ClockSkewSeconds must be between 0 and 300.")
            .ValidateOnStart();

        services.Configure<AdminOptions>(configuration.GetSection(AdminOptions.SectionName));
        services.AddHostedService<DatabaseInitializer>();

        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<IJwtProvider, JwtProvider>();
        services.AddSingleton<IPasswordHasher, PasswordHasher>();
        services.AddSingleton<IRefreshTokenProvider, RefreshTokenProvider>();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer();

        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtOptions>>((options, jwtOptions) =>
            {
                var jwt = jwtOptions.Value;

                options.MapInboundClaims = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwt.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwt.Audience,
                    ValidateLifetime = true,
                    RequireExpirationTime = true,
                    ValidateIssuerSigningKey = true,
                    RequireSignedTokens = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.SigningKey)),
                    ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                    ClockSkew = jwt.ClockSkew,
                    NameClaimType = AuthClaimTypes.UserId,
                    RoleClaimType = AuthClaimTypes.Role
                };

                options.Events = new JwtBearerEvents
                {
                    OnTokenValidated = RejectRevokedSessionAsync
                };
            });

        services.AddAuthorization();

        return services;
    }

    private static async Task RejectRevokedSessionAsync(TokenValidatedContext context)
    {
        if (context.Principal?.GetUserId() is null || context.Principal.GetSessionId() is not { } sessionId)
        {
            context.Fail("Token has no user or session.");
            return;
        }

        var revocation = context.HttpContext.RequestServices.GetRequiredService<ITokenRevocationService>();
        if (await revocation.IsSessionRevokedAsync(sessionId, context.HttpContext.RequestAborted))
        {
            context.Fail("Session has been revoked.");
        }
    }
}
