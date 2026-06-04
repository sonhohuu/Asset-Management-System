using RookiePhase2.Contracts.Responses.Assets;
using RookiePhase2.Services.Common.Constants;

namespace RookiePhase2.ControllerTests.Tests.Assets;

public class CreateAsset_ResponseShape : AssetControllerTestBase
{
    [Fact]
    public async Task CreateAsset_WhenServiceReturnsSuccess_ShouldReturnOk()
    {
        // Arrange
        var request = BuildCreateAssetRequest();
        var asset = BuildAssetDetailResponse();

        ServiceMock
            .Setup(x => x.CreateAssetAsync(request))
            .ReturnsAsync(TResult<AssetDetailResponse>.Success(asset));

        // Act
        var result = await Sut.CreateAsset(request, CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<ApiResponse<AssetDetailResponse?>>(okResult.Value);

        Assert.True(response.Success);
        Assert.Equal("Success", response.Message);
        Assert.Same(asset, response.Data);

        ServiceMock.Verify(x => x.CreateAssetAsync(request), Times.Once);
    }

    [Fact]
    public async Task CreateAsset_WhenServiceReturnsFailure_ShouldReturnBadRequest()
    {
        // Arrange
        var request = BuildCreateAssetRequest();

        ServiceMock
            .Setup(x => x.CreateAssetAsync(request))
            .ReturnsAsync(TResult<AssetDetailResponse>.Failure("Invalid asset data."));

        // Act
        var result = await Sut.CreateAsset(request, CancellationToken.None);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        var response = Assert.IsType<ApiResponse<AssetDetailResponse>>(badRequestResult.Value);

        Assert.False(response.Success);
        Assert.Equal("Invalid asset data.", response.Message);
        Assert.Null(response.Data);

        ServiceMock.Verify(x => x.CreateAssetAsync(request), Times.Once);
    }

    [Fact]
    public async Task CreateAsset_WhenCategoryNotFound_ShouldReturnNotFound()
    {
        // Arrange
        var request = BuildCreateAssetRequest();

        ServiceMock
            .Setup(x => x.CreateAssetAsync(request))
            .ReturnsAsync(TResult<AssetDetailResponse>.Failure("Category Not Found.", ErrorCodes.NOT_FOUND));

        // Act
        var result = await Sut.CreateAsset(request, CancellationToken.None);

        // Assert
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
        var response = Assert.IsType<ApiResponse<AssetDetailResponse>>(notFoundResult.Value);

        Assert.False(response.Success);
        Assert.Equal("Category Not Found.", response.Message);
        Assert.Equal(ErrorCodes.NOT_FOUND.ToString(), response.ErrorCode);
    }
}
