using RookiePhase2.Contracts.Requests.Assets;
using RookiePhase2.Contracts.Responses.Assets;

namespace RookiePhase2.ControllerTests.Tests.Assets;

public class GetAssets_ResponseShape : AssetControllerTestBase
{
    [Fact]
    public async Task GetAssets_ServiceReturnsPaginatedData_Returns200WithSuccessTrue()
    {
        // Arrange
        var items = PageOf(
            new AssetListItemResponse { AssetCode = "LA000001", AssetName = "Laptop Dell" },
            new AssetListItemResponse { AssetCode = "MO000001", AssetName = "Monitor Dell" });
        ServiceMock.Setup(s => s.GetAssetsAsync(It.IsAny<GetAssetListRequest>()))
            .ReturnsAsync(items);
        var request = new GetAssetListRequest();

        // Act
        var result = await Sut.GetAssets(request);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var body = ok.Value.Should().BeOfType<ApiResponse<object>>().Subject;
        body.Success.Should().BeTrue();
    }

    [Fact]
    public async Task GetAssets_ServiceReturnsEmptyPage_Returns200()
    {
        // Arrange
        ServiceMock.Setup(s => s.GetAssetsAsync(It.IsAny<GetAssetListRequest>()))
            .ReturnsAsync(EmptyPage());
        var request = new GetAssetListRequest();

        // Act
        var result = await Sut.GetAssets(request);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.StatusCode.Should().Be(200);
    }

    [Fact]
    public async Task GetAssets_AllQueryParamsProvided_ForwardsExactParamsToService()
    {
        // Arrange
        var categoryId = Guid.NewGuid();
        ServiceMock.Setup(s => s.GetAssetsAsync(It.IsAny<GetAssetListRequest>()))
            .ReturnsAsync(EmptyPage());
        var request = new GetAssetListRequest
        {
            Search = "laptop",
            States = [AssetState.Available],
            CategoryIds = [categoryId],
            SortBy = "assetName",
            SortDir = "desc",
            Page = 3,
            PageSize = 5,
        };

        // Act
        await Sut.GetAssets(request);

        // Assert
        ServiceMock.Verify(s => s.GetAssetsAsync(
            It.Is<GetAssetListRequest>(r =>
                r.Search == "laptop" &&
                r.States!.Single() == AssetState.Available &&
                r.CategoryIds!.Single() == categoryId &&
                r.SortBy == "assetName" &&
                r.SortDir == "desc" &&
                r.Page == 3 &&
                r.PageSize == 5)),
            Times.Once);
    }
}
