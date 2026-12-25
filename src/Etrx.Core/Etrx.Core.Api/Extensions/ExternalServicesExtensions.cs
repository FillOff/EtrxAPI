using Etrx.Core.Application.Interfaces.Api;
using Etrx.Core.Infrastructure.ExternalServices;

namespace Etrx.Core.Api.Extensions;

public static class ExternalServicesExtensions
{
    private static readonly TimeSpan CodeforcesProgressTimeout = TimeSpan.FromSeconds(45);

    public static IServiceCollection AddExternalServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpClient<ICodeforcesProgressClient, CodeforcesProgressClient>(client =>
            client.Timeout = CodeforcesProgressTimeout);
        services.AddHttpClient<ICodeforcesRatingChangesClient, CodeforcesRatingChangesClient>(client =>
            client.Timeout = TimeSpan.FromSeconds(15));
        services.AddHttpClient<ICodeforcesSourceClient, CodeforcesSourceClient>(client =>
        {
            var baseUrl = configuration["CodeforcesSource:BaseUrl"] ?? "http://localhost:8765/";
            client.BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/");
            client.Timeout = TimeSpan.FromSeconds(240);
        });

        return services;
    }
}
