using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RookiePhase2.Repositories.Persistence.Data;
using RookiePhase2.Repositories.Persistence.Interceptor;

namespace RookiePhase2.Repositories;

public static class DependencyInjection
{
    public static IServiceCollection AddRepositoriesLayer(this IServiceCollection services,
        IConfiguration configuration)
        => services
            .AddRepositories()
            .AddPersistence(configuration)
            .AddSeeding()
            .AddInterceptors()
            .AddUtils();

    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IAssetRepository, AssetRepository>();
        services.AddScoped<IAssignmentRepository, AssignmentRepository>();
        services.AddScoped<IReturningRequestRepository, ReturningRequestRepository>();
        return services;
    }

    public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        string connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;

        services.AddDbContext<AppDbContext>((sp, options) =>
            options.UseSqlServer(connectionString)
                    .AddInterceptors(sp.GetRequiredService<AuditSaveChangesInterceptor>()));
        return services;
    }

    public static IServiceCollection AddUtils(this IServiceCollection services)
    {
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        return services;
    }

    public static IServiceCollection AddSeeding(this IServiceCollection services)
    {
        services.AddScoped<DataSeeding>();
        return services;
    }

    public static IServiceCollection AddInterceptors(this IServiceCollection services)
    {
        services.AddScoped<AuditSaveChangesInterceptor>();
        return services;
    }
}
