using System.Net;
using Etrx.Core.Application.Interfaces.Api;
using Etrx.Core.Infrastructure.ExternalServices;

namespace Etrx.Core.Api.Extensions;

public static class ExternalServicesExtensions
{
    private static readonly TimeSpan CodeforcesProgressTimeout = TimeSpan.FromSeconds(45);

    public static IServiceCollection AddExternalServices(this IServiceCollection services)
    {
        services.AddSingleton<CookieContainer>();

        services.AddHttpClient();
        services.AddScoped<ICodeforcesApiService, CodeforcesApiService>();
        services.AddScoped<IDlApiService, DlApiService>();
        services.AddHttpClient<IIoiCodeforcesApiService, IoiCodeforcesApiService>()
            .ConfigurePrimaryHttpMessageHandler(serviceProvider => new HttpClientHandler
            {
                UseCookies = true,
                CookieContainer = serviceProvider.GetRequiredService<CookieContainer>(),
                AllowAutoRedirect = true,
                AutomaticDecompression = DecompressionMethods.All
            });
        services.AddHttpClient<ICodeforcesProgressClient, CodeforcesProgressClient>(client =>
            client.Timeout = CodeforcesProgressTimeout);

        return services;
    }
}
