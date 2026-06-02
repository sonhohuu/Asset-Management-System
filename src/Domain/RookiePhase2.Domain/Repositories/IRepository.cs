namespace RookiePhase2.Domain.Repositories;

public interface IRepository<TEntity> where TEntity : class
{
    Task InsertAsync(TEntity entity);

    Task DeleteAsync(object id);
    Task DeleteAsync(TEntity entity);
    Task UpdateAsync(TEntity entity);
    Task SaveChangesAsync();
    IQueryable<TEntity> IgnoreSoftDelete();
    void Detach(TEntity entity);
}