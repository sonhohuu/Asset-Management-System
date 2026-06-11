using RookiePhase2.Services.Abstraction.Providers;
using RookiePhase2.Services.Common.Options;
using RookiePhase2.Services.Providers;

namespace RookiePhase2.Services;

public static class DependencyInjection
{
    public static IServiceCollection AddServicesLayer(this IServiceCollection services, IConfiguration configuration)
        => services
            .AddJwtOptions(configuration)
            .AddValidatorService()
            .AddProviders()
            .AddServices();

    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IJwtService, JwtService>();
        services.AddScoped<IAuthenticationService, AuthenticationService>();
        services.AddScoped<IDateTimeService, DateTimeService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IAssetService, AssetService>();
        services.AddScoped<IAssignmentService, AssignmentService>();
        services.AddScoped<IReturningRequestService, ReturningRequestService>();
        return services;
    }

    private static IServiceCollection AddProviders(this IServiceCollection services)
    {
        services.AddScoped<IRefreshTokenProvider, RefreshTokenProvider>();
        return services;
    }

    public static IServiceCollection AddValidatorService(this IServiceCollection services)
    {
        services.AddScoped<IValidatorService, ValidatorService>();

        services.AddValidatorsFromAssemblies(AppDomain.CurrentDomain.GetAssemblies()); return services;
    }
    public static IServiceCollection AddJwtOptions(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<JwtOptions>(
            configuration.GetSection(JwtOptions.SectionName));

        return services;
    }
}
