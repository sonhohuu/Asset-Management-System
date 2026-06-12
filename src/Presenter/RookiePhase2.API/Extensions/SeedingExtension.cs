using Microsoft.EntityFrameworkCore;
using RookiePhase2.Repositories.Persistence;
using RookiePhase2.Repositories.Persistence.Data;

namespace RookiePhase2.API.Extensions;

public static class SeedingExtension
{
    public static async Task<IApplicationBuilder> ApplyMigrations(this IApplicationBuilder app)
    {
        using var scope = app.ApplicationServices.CreateScope();

        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        context.Database.Migrate();

        var seeder = scope.ServiceProvider.GetRequiredService<DataSeeding>();
        await seeder.UserSeeding();
        await seeder.CategorySeeding();
        await seeder.AssetSeeding();
        await seeder.AssignmentSeeding();
        await seeder.ReturningRequestSeeding();
        await seeder.SaveChangesAsync();
        return app;
    }

}
