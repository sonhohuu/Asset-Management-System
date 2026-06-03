using RookiePhase2.Contracts.Responses.Assets;
using RookiePhase2.Services.Common.Constants;

namespace RookiePhase2.ControllerTests.Tests.Assets;

public class GetAssetById_ResponseShape : AssetControllerTestBase
{
    [Fact]
    public async Task GetAssetById_WhenServiceReturnsSuccess_ShouldReturnOk()
    {
        // Arrange
        var asset = BuildAssetDetailResponse();
        ServiceMock
            .Setup(x => x.GetAssetByIdAsync(SampleId))
            .ReturnsAsync(TResult<AssetDetailResponse>.Success(asset));

        // Act
        var result = await Sut.GetAssetById(SampleId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<ApiResponse<AssetDetailResponse?>>(okResult.Value);

        Assert.True(response.Success);
        Assert.Equal("Success", response.Message);
        Assert.Same(asset, response.Data);

        ServiceMock.Verify(x => x.GetAssetByIdAsync(SampleId), Times.Once);
    }

    [Fact]
    public async Task GetAssetById_WhenAssetNotFound_ShouldReturnNotFound()
    {
        // Arrange
        ServiceMock
            .Setup(x => x.GetAssetByIdAsync(SampleId))
            .ReturnsAsync(TResult<AssetDetailResponse>.Failure("Asset Not Found.", ErrorCodes.NOT_FOUND));

        // Act
        var result = await Sut.GetAssetById(SampleId);

        // Assert
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
        var response = Assert.IsType<ApiResponse<AssetDetailResponse>>(notFoundResult.Value);

        Assert.False(response.Success);
        Assert.Equal("Asset Not Found.", response.Message);
        Assert.Equal(ErrorCodes.NOT_FOUND.ToString(), response.ErrorCode);

        ServiceMock.Verify(x => x.GetAssetByIdAsync(SampleId), Times.Once);
    }
}
