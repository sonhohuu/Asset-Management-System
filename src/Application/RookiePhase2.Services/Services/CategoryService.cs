using RookiePhase2.Contracts.Requests.Categories;
using RookiePhase2.Contracts.Responses.Validators;
using RookiePhase2.Services.Common.Models;

namespace RookiePhase2.Services.Services;

public class CategoryService(
    ICategoryRepository categoryRepository,
    IValidatorService validatorService
) : ICategoryService
{
    public async Task<TResult> CreateCategoryAsync(CreateCategoryRequest request)
    {
        ValidatorResponse validator = await validatorService.ValidateAsync<CreateCategoryRequest>(request);
        if (!validator.IsSuccess) return TResult.ValidationFailure(
            validator.Errors.ToDictionary(
                item => item.Key,
                item => item.Value.ToArray()));
                
        Category? categoryCheckByName = await categoryRepository.GetCategoryByCategoryNameAsync(request.Name);
        Category? categoryCheckByPrefix = await categoryRepository.GetCategoryByPrefixAsync(request.Prefix);
        if (categoryCheckByName != null) 
            return TResult.Failure("Category is already existed. Please enter a different category!", ErrorCodes.BAD_REQUEST);
        if (categoryCheckByPrefix != null) 
            return TResult.Failure("Prefix is already existed. Please enter a different prefix!", ErrorCodes.BAD_REQUEST);
        await categoryRepository.InsertAsync(new Category()
        {
            Name = request.Name,
            Prefix = request.Prefix
        });
        await categoryRepository.SaveChangesAsync();
        return TResult.Success();
    }

    public async Task<TResult<List<Category>>> GetCategoriesAsync()
    {
        var categories = await categoryRepository.GetCategoriesAsync();
        if (!categories.Any()) 
            return TResult<List<Category>>.Failure("No category found!", ErrorCodes.NOT_FOUND);
        return TResult<List<Category>>.Success(categories);
    }
}