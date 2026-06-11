using Microsoft.Extensions.Logging;
using System.Reflection;

namespace RookiePhase2.Repositories.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext() { }
    public AppDbContext(DbContextOptions<AppDbContext> options, ILogger<AppDbContext> logger) : base(options)
    {
        _logger = logger;
    }

    #region DbSets
    public virtual DbSet<User> Users { get; set; }
    public virtual DbSet<RefreshToken> RefreshTokens { get; set; }
    public virtual DbSet<Category> Categories { get; set; }
    public virtual DbSet<Asset> Assets { get; set; }
    public virtual DbSet<Assignment> Assignments { get; set; }
    public virtual DbSet<ReturningRequest> ReturningRequests { get; set; }
    #endregion

    private readonly ILogger<AppDbContext> _logger;

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        // Cấu hình Soft Delete Filter qua Reflection
        var methodInfo = typeof(AppDbContext)
            .GetMethod(nameof(ConfigureSoftDeleteFilter), BindingFlags.Instance | BindingFlags.Public);

        foreach (var entityType in builder.Model.GetEntityTypes())
        {
            if (!typeof(IDeleteAuditable).IsAssignableFrom(entityType.ClrType)) continue;

            var genericMethod = methodInfo?.MakeGenericMethod(entityType.ClrType);
            genericMethod?.Invoke(this, new object[] { builder });
        }
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        const int maxRetries = 5; // tránh lặp vô hạn khi bị spam cập nhật
        var attempt = 0;

        while (true)
            try
            {
                return await base.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException ex) when (attempt++ < maxRetries)
            {
                _logger.LogWarning(
                    ex, "Concurrency conflict on {saveChangesAsyncName} (attempt {attempt}/{maxRetries}).",
                    nameof(SaveChangesAsync), attempt, maxRetries
                );

                // --- Strategy: DATABASE WINS ---
                // Nạp lại giá trị mới nhất từ DB cho mọi entry bị conflict rồi thử save lại.
                foreach (var entry in ex.Entries)
                    // Nếu entity đã bị xóa ngoài DB, ReloadAsync sẽ ném lỗi → để vòng catch ngoài xử lý
                    await entry.ReloadAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{nameof(SaveChangesAsync)} failed.");
                throw;
            }
    }

    public void ConfigureSoftDeleteFilter<TEntity>(ModelBuilder builder)
    where TEntity : class, IDeleteAuditable
    {
        builder.Entity<TEntity>().HasQueryFilter(e => e.DeletedAtUtc == null);
    }
}
