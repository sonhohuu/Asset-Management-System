using Microsoft.AspNetCore.Authorization;
using RookiePhase2.Contracts.Requests.Categories;
using RookiePhase2.Domain.Entities;
using RookiePhase2.Services.Common.Constants;

namespace RookiePhase2.API.Controllers;

[ApiController]
[Tags("Categories")]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/categories")]
[Authorize(Policy = AppPolicy.AdminOnly)]
public class CategoryController(ICategoryService categoryService) : ControllerBase
{
    [HttpGet()]
    public async Task<IActionResult> GetCategories()
    {
        TResult<List<Category>> result = await categoryService.GetCategoriesAsync();

        if (!result.IsSuccess)
            return NotFound(ApiResponse<string>.Fail(result.Error));
        return Ok(ApiResponse<List<Category>>.Ok(result.Data));
    }

    [HttpPost()]
    public async Task<IActionResult> CreateCategory([FromBody] CreateCategoryRequest request)
    {
        TResult result = await categoryService.CreateCategoryAsync(request);
        if (!result.IsSuccess)
        {
            switch (result.ErrorCode)
            {
                case Services.Common.Constants.ErrorCodes.BAD_REQUEST:
                    return BadRequest(ApiResponse<string>.Fail(result.Error, Services.Common.Constants.ErrorCodes.BAD_REQUEST, result.ValidationErrors));
            }
        }
        return Created();
    }
}
