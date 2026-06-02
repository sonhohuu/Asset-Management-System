using RookiePhase2.Services.Common.Constants;
using System;
using System.Collections.Generic;
using System.Text;

namespace RookiePhase2.ControllerTests.Tests.Assets
{
    public class DeleteAssetControllerTests : AssetControllerTestBase
    {
        [Fact]
        public async Task DeleteAssetAsync_WhenSuccess_ShouldReturnOk()
        {
            // Arrange
            ServiceMock
                .Setup(x => x.DeleteAsset(SampleId))
                .ReturnsAsync(TResult.Success());

            // Act
            var result = await Sut.DeleteAssetAsync(SampleId, CancellationToken.None);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<ApiResponse<object>>(okResult.Value);

            Assert.True(response.Success);
            Assert.Equal("Success", response.Message);

            ServiceMock.Verify(x => x.DeleteAsset(SampleId), Times.Once);
        }

        [Fact]
        public async Task DeleteAssetAsync_WhenFailure_ShouldReturnBadRequest()
        {
            // Arrange
            const string error = "Asset not found.";
            const string errorCode = "NOT_FOUND";

            ServiceMock
                .Setup(x => x.DeleteAsset(SampleId))
                .ReturnsAsync(TResult.Failure(error, ErrorCodes.NOT_FOUND));

            // Act
            var result = await Sut.DeleteAssetAsync(SampleId, CancellationToken.None);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var response = Assert.IsType<ApiResponse<object>>(badRequestResult.Value);

            Assert.False(response.Success);
            Assert.Equal(error, response.Message);
            Assert.Equal(errorCode, response.ErrorCode);

            ServiceMock.Verify(x => x.DeleteAsset(SampleId), Times.Once);
        }
    }
}
