using RookiePhase2.Contracts.Requests.Categories;
using RookiePhase2.Contracts.Responses.Validators;
using RookiePhase2.Services.Common.Constants;

namespace RookiePhase2.ServiceTests.Tests.Categories;

public class CategoryServiceTests
{
    private readonly Mock<ICategoryRepository> _categoryRepository;
    private readonly Mock<IValidatorService> _validatorService;
    private readonly CategoryService _service;

    public CategoryServiceTests()
    {
        _categoryRepository = new Mock<ICategoryRepository>();
        _validatorService = new Mock<IValidatorService>();

        _service = new CategoryService(
            _categoryRepository.Object,
            _validatorService.Object);
    }

    #region CreateCategoryAsync

    public static IEnumerable<object[]> InvalidRequests()
    {
        yield return new object[]
        {
            "Laptop",
            "LA",
            new Dictionary<string, List<string>>
            {
                { "Name", new() { "Name is required" } }
            }
        };

        yield return new object[]
        {
            "",
            "PC",
            new Dictionary<string, List<string>>
            {
                { "Name", new() { "Name cannot be empty" } }
            }
        };

        yield return new object[]
        {
            "Monitor",
            "",
            new Dictionary<string, List<string>>
            {
                { "Prefix", new() { "Prefix cannot be empty" } }
            }
        };
    }

    [Theory]
    [MemberData(nameof(InvalidRequests))]
    public async Task CreateCategoryAsync_ShouldReturnValidationFailure(
        string name,
        string prefix,
        Dictionary<string, List<string>> errors)
    {
        // Arrange
        var request = new CreateCategoryRequest
        {
            Name = name,
            Prefix = prefix
        };

        _validatorService
            .Setup(x => x.ValidateAsync<CreateCategoryRequest>(request))
            .ReturnsAsync(new ValidatorResponse
            {
                IsSuccess = false,
                Errors = errors
            });

        // Act
        var result = await _service.CreateCategoryAsync(request);

        // Assert
        result.IsSuccess.Should().BeFalse();

        _categoryRepository.Verify(
            x => x.GetCategoryByCategoryNameAsync(It.IsAny<string>()),
            Times.Never);

        _categoryRepository.Verify(
            x => x.GetCategoryByPrefixAsync(It.IsAny<string>()),
            Times.Never);

        _categoryRepository.Verify(
            x => x.InsertAsync(It.IsAny<Category>()),
            Times.Never);
    }

    [Theory]
    [InlineData("Laptop", "LP")]
    [InlineData("Monitor", "MN")]
    [InlineData("Personal Computer", "PC")]
    public async Task CreateCategoryAsync_ShouldReturnFailure_WhenCategoryNameExists(
        string name,
        string prefix)
    {
        // Arrange
        var request = new CreateCategoryRequest
        {
            Name = name,
            Prefix = prefix
        };

        _validatorService
            .Setup(x => x.ValidateAsync<CreateCategoryRequest>(request))
            .ReturnsAsync(new ValidatorResponse
            {
                IsSuccess = true
            });

        _categoryRepository
            .Setup(x => x.GetCategoryByCategoryNameAsync(name))
            .ReturnsAsync(new Category());

        // Act
        var result = await _service.CreateCategoryAsync(request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be(ErrorCodes.BAD_REQUEST);

        _categoryRepository.Verify(
            x => x.GetCategoryByCategoryNameAsync(name),
            Times.Once);

        _categoryRepository.Verify(
            x => x.GetCategoryByPrefixAsync(prefix),
            Times.Once);

        _categoryRepository.Verify(
            x => x.InsertAsync(It.IsAny<Category>()),
            Times.Never);

        _categoryRepository.Verify(
            x => x.SaveChangesAsync(),
            Times.Never);

        _categoryRepository.Verify(
            x => x.InsertAsync(It.IsAny<Category>()),
            Times.Never);

        _categoryRepository.Verify(
            x => x.SaveChangesAsync(),
            Times.Never);
    }

    [Theory]
    [InlineData("Laptop", "LP")]
    [InlineData("Monitor", "MN")]
    [InlineData("Personal Computer", "PC")]
    public async Task CreateCategoryAsync_ShouldReturnFailure_WhenPrefixExists(
        string name,
        string prefix)
    {
        // Arrange
        var request = new CreateCategoryRequest
        {
            Name = name,
            Prefix = prefix
        };

        _validatorService
            .Setup(x => x.ValidateAsync<CreateCategoryRequest>(request))
            .ReturnsAsync(new ValidatorResponse
            {
                IsSuccess = true
            });

        _categoryRepository
            .Setup(x => x.GetCategoryByCategoryNameAsync(name))
            .ReturnsAsync((Category?)null);

        _categoryRepository
            .Setup(x => x.GetCategoryByPrefixAsync(prefix))
            .ReturnsAsync(new Category());

        // Act
        var result = await _service.CreateCategoryAsync(request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be(ErrorCodes.BAD_REQUEST);

        _categoryRepository.Verify(
            x => x.InsertAsync(It.IsAny<Category>()),
            Times.Never);

        _categoryRepository.Verify(
            x => x.SaveChangesAsync(),
            Times.Never);
    }

    [Theory]
    [InlineData("Laptop", "LP")]
    [InlineData("Monitor", "MN")]
    [InlineData("Personal Computer", "PC")]
    [InlineData("Keyboard", "KB")]
    [InlineData("Mouse", "MS")]
    public async Task CreateCategoryAsync_ShouldCreateCategorySuccessfully(
        string name,
        string prefix)
    {
        // Arrange
        var request = new CreateCategoryRequest
        {
            Name = name,
            Prefix = prefix
        };

        Category? insertedCategory = null;

        _validatorService
            .Setup(x => x.ValidateAsync<CreateCategoryRequest>(request))
            .ReturnsAsync(new ValidatorResponse
            {
                IsSuccess = true
            });

        _categoryRepository
            .Setup(x => x.GetCategoryByCategoryNameAsync(name))
            .ReturnsAsync((Category?)null);

        _categoryRepository
            .Setup(x => x.GetCategoryByPrefixAsync(prefix))
            .ReturnsAsync((Category?)null);

        _categoryRepository
            .Setup(x => x.InsertAsync(It.IsAny<Category>()))
            .Callback<Category>(c => insertedCategory = c);

        // Act
        var result = await _service.CreateCategoryAsync(request);

        // Assert
        result.IsSuccess.Should().BeTrue();

        insertedCategory.Should().NotBeNull();
        insertedCategory!.Name.Should().Be(name);
        insertedCategory.Prefix.Should().Be(prefix);

        _categoryRepository.Verify(
            x => x.InsertAsync(It.IsAny<Category>()),
            Times.Once);

        _categoryRepository.Verify(
            x => x.SaveChangesAsync(),
            Times.Once);
    }

    [Fact]
    public async Task CreateCategoryAsync_ShouldThrow_WhenSaveChangesThrowsException()
    {
        // Arrange
        var request = new CreateCategoryRequest
        {
            Name = "Laptop",
            Prefix = "LP"
        };

        _validatorService
            .Setup(x => x.ValidateAsync<CreateCategoryRequest>(request))
            .ReturnsAsync(new ValidatorResponse
            {
                IsSuccess = true
            });

        _categoryRepository
            .Setup(x => x.GetCategoryByCategoryNameAsync(It.IsAny<string>()))
            .ReturnsAsync((Category?)null);

        _categoryRepository
            .Setup(x => x.GetCategoryByPrefixAsync(It.IsAny<string>()))
            .ReturnsAsync((Category?)null);

        _categoryRepository
            .Setup(x => x.SaveChangesAsync())
            .ThrowsAsync(new Exception("Database error"));

        // Act
        Func<Task> act = async () =>
            await _service.CreateCategoryAsync(request);

        // Assert
        await act.Should().ThrowAsync<Exception>();
    }

    #endregion

    #region GetCategoriesAsync

    [Fact]
    public async Task GetCategoriesAsync_ShouldReturnNotFound_WhenNoCategoryExists()
    {
        // Arrange
        _categoryRepository
            .Setup(x => x.GetCategoriesAsync())
            .ReturnsAsync(new List<Category>());

        // Act
        var result = await _service.GetCategoriesAsync();

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be(ErrorCodes.NOT_FOUND);
    }

    public static IEnumerable<object[]> CategoryLists()
    {
        yield return new object[]
        {
            new List<Category>
            {
                new() { Name = "Laptop", Prefix = "LP" }
            }
        };

        yield return new object[]
        {
            new List<Category>
            {
                new() { Name = "Laptop", Prefix = "LP" },
                new() { Name = "Monitor", Prefix = "MN" }
            }
        };

        yield return new object[]
        {
            new List<Category>
            {
                new() { Name = "Laptop", Prefix = "LP" },
                new() { Name = "Monitor", Prefix = "MN" },
                new() { Name = "PC", Prefix = "PC" }
            }
        };
    }

    [Theory]
    [MemberData(nameof(CategoryLists))]
    public async Task GetCategoriesAsync_ShouldReturnCategories(
        List<Category> categories)
    {
        // Arrange
        _categoryRepository
            .Setup(x => x.GetCategoriesAsync())
            .ReturnsAsync(categories);

        // Act
        var result = await _service.GetCategoriesAsync();

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().BeEquivalentTo(categories);
    }

    [Fact]
    public async Task GetCategoriesAsync_ShouldThrow_WhenRepositoryThrows()
    {
        // Arrange
        _categoryRepository
            .Setup(x => x.GetCategoriesAsync())
            .ThrowsAsync(new Exception("Database error"));

        // Act
        Func<Task> act = async () =>
            await _service.GetCategoriesAsync();

        // Assert
        await act.Should().ThrowAsync<Exception>();
    }

    #endregion
}