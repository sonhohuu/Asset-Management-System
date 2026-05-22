using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RookiePhase2.Services.Abstraction.Services;
using RookiePhase2.Services.Abstraction.Validation;
using RookiePhase2.Services.Services;
using RookiePhase2.Services.Validators;

namespace RookiePhase2.Services;

public static class DependencyInjection
{
    public static IServiceCollection AddServicesLayer(this IServiceCollection services, IConfiguration configuration)
        => services
            .AddValidatorService()
            .AddServices();

    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddScoped<IUserService, UserService>();
        return services;
    }

    public static IServiceCollection AddValidatorService(this IServiceCollection services)
    {
        services.AddScoped<IValidatorService, ValidatorService>();
        return services;
    }
}