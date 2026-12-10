using Etrx.Auth.Api.Services;
using Etrx.Auth.Application.Interfaces.Services;
using Microsoft.AspNetCore.HttpOverrides;

namespace Etrx.Auth.Api.Extensions;

public static class PresentationExtensions
{
    public static IServiceCollection AddPresentation(this IServiceCollection services)
    {
        services.AddControllers();
        services.AddProblemDetails();
        services.AddOpenApi();

        services.AddHttpContextAccessor();
        services.AddScoped<IClientContext, ClientContext>();

        services.Configure<ForwardedHeadersOptions>(options =>
        {
            options.ForwardedHeaders = ForwardedHeaders.XForwardedFor;
            options.ForwardLimit = 1;
            options.KnownIPNetworks.Clear();
            options.KnownProxies.Clear();
        });

        return services;
    }
}
