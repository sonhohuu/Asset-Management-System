using RookiePhase2.Domain.Entities;

namespace RookiePhase2.Domain.Repositories;

public interface ICategoryRepository : IRepository<Category>
{
    public Task<List<Category>> GetCategoriesAsync();
    public Task<Category?> GetCategoryByIdAsync(Guid id);
    public Task<Category?> GetCategoryByCategoryNameAsync(string categoryName);
    public Task<Category?> GetCategoryByPrefixAsync(string prefix);
    public Task<bool> AnyAsync();
}