using Etrx.Loaders.Codeforces.Application.Interfaces.Api;
using Etrx.Loaders.Codeforces.Infrastructure.ExternalServices;

namespace Etrx.Loaders.Codeforces.Api.Extensions;

public static class ExternalServicesExtensions
{
    public static IServiceCollection AddExternalServices(this IServiceCollection services)
    {
        services.AddHttpClient();
        services.AddScoped<ICodeforcesApiService, CodeforcesApiService>();
        services.AddScoped<IDlApiService, DlApiService>();

        return services;
    }
}
