using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using RookiePhase2.Domain.Repositories;
using RookiePhase2.Repositories.Persistence;

namespace RookiePhase2.Repositories.Repositories;

public class Repository<TEntity>(AppDbContext context) : IRepository<TEntity> where TEntity : class
{
    public async Task InsertAsync(TEntity entity)
    {
        await context.Set<TEntity>().AddAsync(entity);
    }

    public async Task UpdateAsync(TEntity entity)
    {
        context.Entry(entity).State = EntityState.Modified;
    }

    public async Task DeleteAsync(object id)
    {
        TEntity? entityToDelete = await context.Set<TEntity>().FindAsync(id);
        Console.WriteLine(entityToDelete == null);
        if (entityToDelete != null) await DeleteAsync(entityToDelete);
    }

    public async Task DeleteAsync(TEntity entity)
    {
        if (context.Entry(entity).State == EntityState.Detached)
        {
            context.Set<TEntity>().Attach(entity);
        }
        context.Set<TEntity>().Remove(entity);
    }

    public async Task SaveChangesAsync()
    {
        await context.SaveChangesAsync();
    }
}