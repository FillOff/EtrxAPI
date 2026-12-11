using System.Net;
using Etrx.Loaders.IoiCodeforces.Application.Interfaces.Api;
using Etrx.Loaders.IoiCodeforces.Infrastructure.ExternalServices;

namespace Etrx.Loaders.IoiCodeforces.Api.Extensions;

public static class ExternalServicesExtensions
{
    public static IServiceCollection AddExternalServices(this IServiceCollection services)
    {
        services.AddSingleton<CookieContainer>();

        services.AddHttpClient<IIoiCodeforcesApiService, IoiCodeforcesApiService>()
            .ConfigurePrimaryHttpMessageHandler(serviceProvider => new HttpClientHandler
            {
                UseCookies = true,
                CookieContainer = serviceProvider.GetRequiredService<CookieContainer>(),
                AllowAutoRedirect = true,
                AutomaticDecompression = DecompressionMethods.All
            });

        return services;
    }
}
