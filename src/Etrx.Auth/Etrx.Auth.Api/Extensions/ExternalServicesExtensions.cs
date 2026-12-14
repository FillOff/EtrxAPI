using Etrx.Auth.Application.Interfaces.Api;
using Etrx.Auth.Application.Options;
using Etrx.Auth.Infrastructure.ExternalServices;
using Microsoft.Extensions.Options;

namespace Etrx.Auth.Api.Extensions;

public static class ExternalServicesExtensions
{
    public static IServiceCollection AddDlApi(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<DlApiOptions>()
            .Bind(configuration.GetSection(DlApiOptions.SectionName))
            .Validate(o => Uri.TryCreate(o.BaseUrl, UriKind.Absolute, out _), "DlApi:BaseUrl must be an absolute URL.")
            .Validate(o => o.TimeoutSeconds is > 0 and <= 60, "DlApi:TimeoutSeconds must be between 1 and 60.")
            .ValidateOnStart();

        services.AddHttpClient<IDlApiService, DlApiService>((serviceProvider, client) =>
        {
            var options = serviceProvider.GetRequiredService<IOptions<DlApiOptions>>().Value;

            client.BaseAddress = new Uri(options.BaseUrl.TrimEnd('/') + "/");
            client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds);
        });

        return services;
    }

    public static IServiceCollection AddCoreApi(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<CoreApiOptions>()
            .Bind(configuration.GetSection(CoreApiOptions.SectionName))
            .Validate(o => string.IsNullOrWhiteSpace(o.BaseUrl) || Uri.TryCreate(o.BaseUrl, UriKind.Absolute, out _),
                "CoreApi:BaseUrl must be an absolute URL.")
            .Validate(o => o.TimeoutSeconds is > 0 and <= 60, "CoreApi:TimeoutSeconds must be between 1 and 60.")
            .ValidateOnStart();

        services.AddHttpClient<ICoreApiService, CoreApiService>((serviceProvider, client) =>
        {
            var options = serviceProvider.GetRequiredService<IOptions<CoreApiOptions>>().Value;

            if (!string.IsNullOrWhiteSpace(options.BaseUrl))
            {
                client.BaseAddress = new Uri(options.BaseUrl.TrimEnd('/') + "/");
            }

            client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds);
        });

        return services;
    }
}
