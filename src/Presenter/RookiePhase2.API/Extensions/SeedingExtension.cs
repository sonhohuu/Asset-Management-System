using RookiePhase2.Repositories.Persistence.Data;

namespace RookiePhase2.API.Extensions;

public static class SeedingExtension
{
    public static async Task<IApplicationBuilder> ApplyMigrations(this IApplicationBuilder app)
    {
        using var scope = app.ApplicationServices.CreateScope();
        var seeder = scope.ServiceProvider.GetRequiredService<DataSeeding>();
        await seeder.UserSeeding();
        return app;
    }
}