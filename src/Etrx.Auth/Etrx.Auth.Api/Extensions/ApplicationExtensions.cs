using Etrx.Auth.Application.Interfaces.Services;
using Etrx.Auth.Application.Services;
using FluentValidation;

namespace Etrx.Auth.Api.Extensions;

public static class ApplicationExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(typeof(AuthService).Assembly);

        services.AddScoped<IValidationService, ValidationService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserService, UserService>();

        return services;
    }
}
