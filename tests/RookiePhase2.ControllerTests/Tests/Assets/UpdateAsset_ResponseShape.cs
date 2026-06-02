using Microsoft.AspNetCore.Http;
using RookiePhase2.Contracts.Requests.Assets;
using RookiePhase2.Services.Common.Constants;

namespace RookiePhase2.ControllerTests.Tests.Assets;

public class UpdateAsset_ResponseShape : AssetControllerTestBase
{
    // ── Success ───────────────────────────────────────────────────────────

    [Fact]
    public async Task UpdateAsset_WhenServiceReturnsSuccess_ShouldReturnOk()
    {
        // Arrange
        var request = BuildUpdateAssetRequest();

        ServiceMock
            .Setup(x => x.UpdateAssetAsync(It.Is<UpdateAssetRequest>(r => r.Id == SampleId)))
            .ReturnsAsync(TResult.Success());

        // Act
        var result = await Sut.UpdateAsset(SampleId, request);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<ApiResponse<object>>(okResult.Value);

        response.Success.Should().BeTrue();
        response.Message.Should().Be("Operation completed successfully");
        response.Data.Should().BeNull();

        ServiceMock.Verify(
            x => x.UpdateAssetAsync(It.Is<UpdateAssetRequest>(r => r.Id == SampleId)),
            Times.Once);
    }

    // ── Not found ─────────────────────────────────────────────────────────

    [Fact]
    public async Task UpdateAsset_WhenAssetNotFound_ShouldReturnNotFound()
    {
        // Arrange
        var request = BuildUpdateAssetRequest();

        ServiceMock
            .Setup(x => x.UpdateAssetAsync(It.IsAny<UpdateAssetRequest>()))
            .ReturnsAsync(TResult.Failure("Asset not found.", ErrorCodes.NOT_FOUND));

        // Act
        var result = await Sut.UpdateAsset(SampleId, request);

        // Assert
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
        var response = Assert.IsType<ApiResponse<object>>(notFoundResult.Value);

        response.Success.Should().BeFalse();
        response.Message.Should().Be("Asset not found.");

        ServiceMock.Verify(
            x => x.UpdateAssetAsync(It.IsAny<UpdateAssetRequest>()),
            Times.Once);
    }

    // ── Validation failure ────────────────────────────────────────────────

    [Fact]
    public async Task UpdateAsset_WhenServiceReturnsFailure_ShouldReturnBadRequest()
    {
        // Arrange
        var request = BuildUpdateAssetRequest();

        ServiceMock
            .Setup(x => x.UpdateAssetAsync(It.IsAny<UpdateAssetRequest>()))
            .ReturnsAsync(TResult.Failure("Asset Name is required."));

        // Act
        var result = await Sut.UpdateAsset(SampleId, request);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        var response = Assert.IsType<ApiResponse<object>>(badRequestResult.Value);

        response.Success.Should().BeFalse();
        response.Message.Should().Be("Asset Name is required.");
        response.Data.Should().BeNull();

        ServiceMock.Verify(
            x => x.UpdateAssetAsync(It.IsAny<UpdateAssetRequest>()),
            Times.Once);
    }

    // ── Unauthorized ──────────────────────────────────────────────────────

    [Fact]
    public async Task UpdateAsset_WhenUnauthorized_ShouldReturnUnauthorized()
    {
        // Arrange
        var request = BuildUpdateAssetRequest();

        ServiceMock
            .Setup(x => x.UpdateAssetAsync(It.IsAny<UpdateAssetRequest>()))
            .ReturnsAsync(TResult.Failure("Unauthorized.", ErrorCodes.UNAUTHORIZED));

        // Act
        var result = await Sut.UpdateAsset(SampleId, request);

        // Assert
        var unauthorizedResult = Assert.IsType<UnauthorizedObjectResult>(result);
        var response = Assert.IsType<ApiResponse<object>>(unauthorizedResult.Value);

        response.Success.Should().BeFalse();
        response.Message.Should().Be("Unauthorized.");
    }

    // ── Forbidden ─────────────────────────────────────────────────────────

    [Fact]
    public async Task UpdateAsset_WhenForbidden_ShouldReturnForbidden()
    {
        // Arrange
        var request = BuildUpdateAssetRequest();

        ServiceMock
            .Setup(x => x.UpdateAssetAsync(It.IsAny<UpdateAssetRequest>()))
            .ReturnsAsync(TResult.Failure("Forbidden.", ErrorCodes.FORBIDDEN));

        // Act
        var result = await Sut.UpdateAsset(SampleId, request);

        // Assert
        var objectResult = Assert.IsType<ObjectResult>(result);
        var response = Assert.IsType<ApiResponse<object>>(objectResult.Value);

        objectResult.StatusCode.Should().Be(StatusCodes.Status403Forbidden);
        response.Success.Should().BeFalse();
        response.Message.Should().Be("Forbidden.");
    }

    // ── Route id binding ──────────────────────────────────────────────────

    [Fact]
    public async Task UpdateAsset_ShouldBindRouteIdToRequest()
    {
        // Arrange
        var routeId = Guid.NewGuid();
        var request = BuildUpdateAssetRequest();

        UpdateAssetRequest? captured = null;
        ServiceMock
            .Setup(x => x.UpdateAssetAsync(It.IsAny<UpdateAssetRequest>()))
            .Callback<UpdateAssetRequest>(r => captured = r)
            .ReturnsAsync(TResult.Success());

        // Act
        await Sut.UpdateAsset(routeId, request);

        // Assert — controller phải gán request.Id = id từ route
        captured.Should().NotBeNull();
        captured!.Id.Should().Be(routeId);
    }
}
