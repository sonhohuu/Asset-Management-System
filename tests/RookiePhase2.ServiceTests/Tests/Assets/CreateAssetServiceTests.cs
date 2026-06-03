using RookiePhase2.Contracts.Requests.Assets;
using RookiePhase2.Services.Common.Constants;

namespace RookiePhase2.ServiceTests.Tests.Assets;

public class CreateAssetServiceTests : AssetServiceTestBase
{
    [Fact]
    public async Task CreateAsset_ValidRequest_ReturnsSuccess()
    {
        // Arrange
        CategoryRepoMock.Setup(r => r.GetCategoryByIdAsync(CategoryId))
            .ReturnsAsync(ExistingCategory());
        RepoMock.Setup(r => r.GetLatestAssetNumberByPrefixAsync("LA"))
            .ReturnsAsync(0);

        // Act
        var result = await Sut.CreateAssetAsync(ValidCreateRequest());

        // Assert
        result.IsSuccess.Should().BeTrue();
        RepoMock.Verify(r => r.InsertAsync(It.IsAny<Asset>()), Times.Once);
        RepoMock.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task CreateAsset_ValidRequest_CallsValidatorService()
    {
        // Arrange
        CategoryRepoMock.Setup(r => r.GetCategoryByIdAsync(CategoryId))
            .ReturnsAsync(ExistingCategory());
        RepoMock.Setup(r => r.GetLatestAssetNumberByPrefixAsync("LA"))
            .ReturnsAsync(0);
        var request = ValidCreateRequest();

        // Act
        await Sut.CreateAssetAsync(request);

        // Assert
        ValidatorMock.Verify(v => v.ValidateAsync(request), Times.Once);
    }

    [Fact]
    public async Task CreateAsset_ValidRequest_InsertsAssetWithGeneratedCodeAndFields()
    {
        // Arrange
        var request = ValidCreateRequest();
        CategoryRepoMock.Setup(r => r.GetCategoryByIdAsync(CategoryId))
            .ReturnsAsync(ExistingCategory());
        RepoMock.Setup(r => r.GetLatestAssetNumberByPrefixAsync("LA"))
            .ReturnsAsync(7);

        Asset? captured = null;
        RepoMock.Setup(r => r.InsertAsync(It.IsAny<Asset>()))
            .Callback<Asset>(a => captured = a);

        // Act
        await Sut.CreateAssetAsync(request);

        // Assert
        captured.Should().NotBeNull();
        captured!.AssetCode.Should().Be("LA000008");
        captured.AssetName.Should().Be(request.AssetName);
        captured.CategoryId.Should().Be(request.CategoryId);
        captured.Specification.Should().Be(request.Specification);
        captured.InstalledDate.Should().Be(request.InstalledDate.Date);
        captured.State.Should().Be(request.State);
        captured.Location.Should().Be(Location.HCM);
    }

    [Fact]
    public async Task CreateAsset_ValidRequest_MapsResponseFieldsCorrectly()
    {
        // Arrange
        var request = ValidCreateRequest();
        var category = ExistingCategory();
        CategoryRepoMock.Setup(r => r.GetCategoryByIdAsync(CategoryId))
            .ReturnsAsync(category);
        RepoMock.Setup(r => r.GetLatestAssetNumberByPrefixAsync("LA"))
            .ReturnsAsync(1);

        // Act
        var result = await Sut.CreateAssetAsync(request);

        // Assert
        result.Data.AssetCode.Should().Be("LA000002");
        result.Data.AssetName.Should().Be(request.AssetName);
        result.Data.CategoryId.Should().Be(category.Id);
        result.Data.CategoryName.Should().Be(category.Name);
        result.Data.Specification.Should().Be(request.Specification);
        result.Data.InstalledDate.Should().Be(request.InstalledDate.Date);
        result.Data.State.Should().Be(request.State);
        result.Data.Location.Should().Be(Location.HCM.ToString());
    }

    [Fact]
    public async Task CreateAsset_CategoryNotFound_ReturnsNotFoundAndDoesNotInsert()
    {
        // Arrange
        CategoryRepoMock.Setup(r => r.GetCategoryByIdAsync(CategoryId))
            .ReturnsAsync((Category?)null);

        // Act
        var result = await Sut.CreateAssetAsync(ValidCreateRequest());

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be(ErrorCodes.NOT_FOUND);
        result.Error.Should().Contain("Category");
        RepoMock.Verify(r => r.InsertAsync(It.IsAny<Asset>()), Times.Never);
        RepoMock.Verify(r => r.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task CreateAsset_InvalidCurrentUserLocation_ReturnsFailureWithoutHittingCategoryRepo()
    {
        // Arrange
        CurrentUserMock.Setup(x => x.Location).Returns("Unknown");

        // Act
        var result = await Sut.CreateAssetAsync(ValidCreateRequest());

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Invalid current user location claim.");
        CategoryRepoMock.Verify(r => r.GetCategoryByIdAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsset_EmptyName_ReturnsFailureWithoutHittingRepo()
    {
        // Arrange
        var request = new CreateAssetRequest
        {
            AssetName = "",
            CategoryId = CategoryId,
            Specification = "Core i5, 8GB RAM",
            InstalledDate = new DateTime(2024, 3, 15),
            State = AssetState.Available,
        };

        // Act
        var result = await Sut.CreateAssetAsync(request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        ValidatorMock.Verify(v => v.ValidateAsync(It.IsAny<CreateAssetRequest>()), Times.Never);
        CategoryRepoMock.Verify(r => r.GetCategoryByIdAsync(It.IsAny<Guid>()), Times.Never);
        RepoMock.Verify(r => r.InsertAsync(It.IsAny<Asset>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsset_AssignedState_ReturnsFailureWithoutHittingRepo()
    {
        // Arrange
        var request = new CreateAssetRequest
        {
            AssetName = "Laptop HP Elitebook",
            CategoryId = CategoryId,
            Specification = "Core i5, 8GB RAM",
            InstalledDate = new DateTime(2024, 3, 15),
            State = AssetState.Assgined,
        };

        // Act
        var result = await Sut.CreateAssetAsync(request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        ValidatorMock.Verify(v => v.ValidateAsync(It.IsAny<CreateAssetRequest>()), Times.Never);
        RepoMock.Verify(r => r.InsertAsync(It.IsAny<Asset>()), Times.Never);
    }
}
