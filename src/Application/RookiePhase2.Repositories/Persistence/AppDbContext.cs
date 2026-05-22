using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using RookiePhase2.Domain.Entities;

namespace RookiePhase2.Repositories.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext() { }
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
