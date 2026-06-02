using RookiePhase2.Contracts.Requests.Categories;
using RookiePhase2.Domain.Entities;
using RookiePhase2.Services.Common.Constants;

namespace RookiePhase2.ControllerTests.Tests.Categories;

public class CategoryControllerTests
{
    private readonly Mock<ICategoryService> _categoryService;
    private readonly CategoryController _controller;

    public CategoryControllerTests()
    {
        _categoryService = new Mock<ICategoryService>();

        _controller = new CategoryController(
            _categoryService.Object);
    }

    #region GetCategories

    [Fact]
    public async Task GetCategories_ShouldReturnOk_WhenSingleCategoryExists()
    {
        // Arrange
        var categories = new List<Category>
        {
            new()
            {
                Name = "Laptop",
                Prefix = "LP"
            }
        };

        _categoryService
            .Setup(x => x.GetCategoriesAsync())
            .ReturnsAsync(TResult<List<Category>>
                .Success(categories));

        // Act
        var result = await _controller.GetCategories();

        // Assert
        var okResult = result.Should()
            .BeOfType<OkObjectResult>()
            .Subject;

        okResult.StatusCode.Should().Be(200);

        _categoryService.Verify(
            x => x.GetCategoriesAsync(),
            Times.Once);
    }

    [Fact]
    public async Task GetCategories_ShouldReturnOk_WhenMultipleCategoriesExist()
    {
        // Arrange
        var categories = new List<Category>
        {
            new() { Name = "Laptop", Prefix = "LP" },
            new() { Name = "Monitor", Prefix = "MN" },
            new() { Name = "PC", Prefix = "PC" }
        };

        _categoryService
            .Setup(x => x.GetCategoriesAsync())
            .ReturnsAsync(TResult<List<Category>>
                .Success(categories));

        // Act
        var result = await _controller.GetCategories();

        // Assert
        result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public async Task GetCategories_ShouldReturnNotFound_WhenNoCategoryFound()
    {
        // Arrange
        _categoryService
            .Setup(x => x.GetCategoriesAsync())
            .ReturnsAsync(
                TResult<List<Category>>
                    .Failure(
                        "No category found!",
                        ErrorCodes.NOT_FOUND));

        // Act
        var result = await _controller.GetCategories();

        // Assert
        var notFoundResult = result.Should()
            .BeOfType<NotFoundObjectResult>()
            .Subject;

        notFoundResult.StatusCode.Should().Be(404);
    }

    [Fact]
    public async Task GetCategories_ShouldCallServiceExactlyOnce()
    {
        // Arrange
        _categoryService
            .Setup(x => x.GetCategoriesAsync())
            .ReturnsAsync(
                TResult<List<Category>>
                    .Failure("Error", ErrorCodes.NOT_FOUND));

        // Act
        await _controller.GetCategories();

        // Assert
        _categoryService.Verify(
            x => x.GetCategoriesAsync(),
            Times.Once);
    }

    #endregion

    #region CreateCategory

    public static IEnumerable<object[]> ValidCategoryRequests()
    {
        yield return new object[]
        {
            new CreateCategoryRequest
            {
                Name = "Laptop",
                Prefix = "LP"
            }
        };

        yield return new object[]
        {
            new CreateCategoryRequest
            {
                Name = "Monitor",
                Prefix = "MN"
            }
        };

        yield return new object[]
        {
            new CreateCategoryRequest
            {
                Name = "Personal Computer",
                Prefix = "PC"
            }
        };

        yield return new object[]
        {
            new CreateCategoryRequest
            {
                Name = "Keyboard",
                Prefix = "KB"
            }
        };
    }

    [Theory]
    [MemberData(nameof(ValidCategoryRequests))]
    public async Task CreateCategory_ShouldReturnCreated_WhenSuccess(
        CreateCategoryRequest request)
    {
        // Arrange
        _categoryService
            .Setup(x => x.CreateCategoryAsync(request))
            .ReturnsAsync(TResult.Success());

        // Act
        var result = await _controller.CreateCategory(request);

        // Assert
        result.Should().BeOfType<CreatedResult>();

        _categoryService.Verify(
            x => x.CreateCategoryAsync(request),
            Times.Once);
    }

    [Theory]
    [MemberData(nameof(ValidCategoryRequests))]
    public async Task CreateCategory_ShouldReturnBadRequest_WhenValidationFails(
        CreateCategoryRequest request)
    {
        // Arrange
        _categoryService
            .Setup(x => x.CreateCategoryAsync(request))
            .ReturnsAsync(
                TResult.ValidationFailure(
                    new Dictionary<string, string[]>
                    {
                        {
                            "Name",
                            ["Name is required"]
                        }
                    }));

        // Act
        var result = await _controller.CreateCategory(request);

        // Assert
        var badRequestResult = result.Should()
            .BeOfType<BadRequestObjectResult>()
            .Subject;

        badRequestResult.StatusCode.Should().Be(400);
    }

    [Theory]
    [MemberData(nameof(ValidCategoryRequests))]
    public async Task CreateCategory_ShouldReturnBadRequest_WhenCategoryAlreadyExists(
        CreateCategoryRequest request)
    {
        // Arrange
        _categoryService
            .Setup(x => x.CreateCategoryAsync(request))
            .ReturnsAsync(
                TResult.Failure(
                    "Category is already existed",
                    ErrorCodes.BAD_REQUEST));

        // Act
        var result = await _controller.CreateCategory(request);

        // Assert
        var badRequestResult = result.Should()
            .BeOfType<BadRequestObjectResult>()
            .Subject;

        badRequestResult.StatusCode.Should().Be(400);
    }

    [Fact]
    public async Task CreateCategory_ShouldCallServiceExactlyOnce()
    {
        // Arrange
        var request = new CreateCategoryRequest
        {
            Name = "Laptop",
            Prefix = "LP"
        };

        _categoryService
            .Setup(x => x.CreateCategoryAsync(request))
            .ReturnsAsync(TResult.Success());

        // Act
        await _controller.CreateCategory(request);

        // Assert
        _categoryService.Verify(
            x => x.CreateCategoryAsync(request),
            Times.Once);
    }

    [Fact]
    public async Task CreateCategory_ShouldReturnCreatedResult_With201StatusCode()
    {
        // Arrange
        var request = new CreateCategoryRequest
        {
            Name = "Laptop",
            Prefix = "LP"
        };

        _categoryService
            .Setup(x => x.CreateCategoryAsync(request))
            .ReturnsAsync(TResult.Success());

        // Act
        var result = await _controller.CreateCategory(request);

        // Assert
        var createdResult = result.Should()
            .BeOfType<CreatedResult>()
            .Subject;

        createdResult.StatusCode.Should().Be(201);
    }

    #endregion
}