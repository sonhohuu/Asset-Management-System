using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RookiePhase2.Domain.Abstraction;
using RookiePhase2.Domain.Repositories;
using RookiePhase2.Repositories.Persistence;
using RookiePhase2.Repositories.Repositories;
using RookiePhase2.Repositories.Utils;

namespace RookiePhase2.Repositories;

public static class DependencyInjection
{
    public static IServiceCollection AddRepositoriesLayer(this IServiceCollection services,
        IConfiguration configuration)
        => services
            .AddRepositories()
            .AddPersistence(configuration)
            .AddUtils();

    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<IUserRepository, UserRepository>();
        return services;
    }

    public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        string connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(connectionString));
        return services;
    }

    public static IServiceCollection AddUtils(this IServiceCollection services)
    {
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        return services;
    }
}