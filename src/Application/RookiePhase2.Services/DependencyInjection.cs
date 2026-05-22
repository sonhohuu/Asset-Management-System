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