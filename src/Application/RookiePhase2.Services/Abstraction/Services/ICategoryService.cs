using RookiePhase2.Contracts.Requests.Categories;
using RookiePhase2.Services.Common.Models;

namespace RookiePhase2.Services.Abstraction.Services;

public interface ICategoryService
{
    public Task<TResult<List<Category>>> GetCategoriesAsync();
    public Task<TResult> CreateCategoryAsync(CreateCategoryRequest request);
}