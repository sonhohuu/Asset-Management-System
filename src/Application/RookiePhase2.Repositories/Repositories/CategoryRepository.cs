namespace RookiePhase2.Repositories.Repositories;

public class CategoryRepository(AppDbContext context) : Repository<Category>(context), ICategoryRepository
{
    public async Task<bool> AnyAsync()
    {
        return await context.Categories.AnyAsync();
    }

    public async Task<List<Category>> GetCategoriesAsync()
    {
        return await context.Categories.ToListAsync();
    }

    public async Task<Category?> GetCategoryByIdAsync(Guid id)
    {
        return await context.Categories.FirstOrDefaultAsync(item => item.Id == id);
    }

    public async Task<Category?> GetCategoryByCategoryNameAsync(string categoryName)
    {
        return await context.Categories.FirstOrDefaultAsync(item => item.Name.Equals(categoryName));
    }

    public async Task<Category?> GetCategoryByPrefixAsync(string prefix)
    {
        return await context.Categories.FirstOrDefaultAsync(item => item.Prefix.Equals(prefix));
    }
}