using RookiePhase2.Contracts.Requests.Assignments;
using RookiePhase2.Contracts.Responses.Assignments;
using RookiePhase2.Repositories.Interface;

namespace RookiePhase2.ControllerTests.Tests.MyAssignments;

public class GetMyAssignmentsControllerTests
{
    private readonly Mock<IAssignmentService> _serviceMock = new();
    private readonly Mock<ICurrentUserService> _currentUserMock = new();
    private readonly MyAssignmentController _sut;

    private static readonly Guid SampleId =
        Guid.Parse("00000000-0000-0000-0000-000000000099");

    private static readonly Guid SampleUserId =
        Guid.Parse("00000000-0000-0000-0000-000000000001");

    public GetMyAssignmentsControllerTests()
    {
        _sut = new MyAssignmentController(_serviceMock.Object, _currentUserMock.Object);
    }

    private static AssignmentDetailResponse BuildDetail() => new()
    {
        Id = SampleId,
        AssetCode = "LA000001",
        AssetName = "Laptop Dell XPS",
        Specification = "Core i7, 16GB RAM",
        AssignedTo = "johndoe",
        AssignedBy = "adminuser",
        AssignedDate = new DateTime(2026, 1, 10),
        State = 0,
        Note = "Handle with care",
    };

    [Fact]
    public async Task GetMyAssignments_WhenSuccess_ReturnsOk()
    {
        // Arrange
        var paged = new Paginate<MyAssignmentListItemResponse>
        {
            Page = 1, Size = 5, Total = 0, TotalPages = 0, Items = [],
        };
        _serviceMock.Setup(s => s.GetMyAssignmentsAsync(It.IsAny<GetMyAssignmentListRequest>()))
            .ReturnsAsync(paged);

        // Act
        var result = await _sut.GetMyAssignments(new GetMyAssignmentListRequest());

        // Assert
        var ok = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<ApiResponse<object>>(ok.Value);
        Assert.True(response.Success);

        _serviceMock.Verify(s => s.GetMyAssignmentsAsync(It.IsAny<GetMyAssignmentListRequest>()), Times.Once);
    }

    [Fact]
    public async Task GetMyAssignmentById_WhenSuccess_ReturnsOk()
    {
        // Arrange
        var detail = BuildDetail();
        _currentUserMock.Setup(x => x.UserId).Returns(SampleUserId);
        _serviceMock.Setup(s => s.GetMyAssignmentByIdAsync(SampleId, SampleUserId))
            .ReturnsAsync(TResult<AssignmentDetailResponse>.Success(detail));

        // Act
        var result = await _sut.GetMyAssignmentById(SampleId);

        // Assert
        var ok = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<ApiResponse<AssignmentDetailResponse?>>(ok.Value);
        Assert.True(response.Success);
        Assert.Same(detail, response.Data);

        _serviceMock.Verify(s => s.GetMyAssignmentByIdAsync(SampleId, SampleUserId), Times.Once);
    }

    [Fact]
    public async Task GetMyAssignmentById_WhenNoUserId_ReturnsUnauthorized()
    {
        // Arrange
        _currentUserMock.Setup(x => x.UserId).Returns((Guid?)null);

        // Act
        var result = await _sut.GetMyAssignmentById(SampleId);

        // Assert
        Assert.IsType<UnauthorizedResult>(result);

        _serviceMock.Verify(s => s.GetMyAssignmentByIdAsync(It.IsAny<Guid>(), It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task GetMyAssignmentById_WhenNotFound_ReturnsNotFound()
    {
        // Arrange
        _currentUserMock.Setup(x => x.UserId).Returns(SampleUserId);
        _serviceMock.Setup(s => s.GetMyAssignmentByIdAsync(SampleId, SampleUserId))
            .ReturnsAsync(TResult<AssignmentDetailResponse>.Failure("Assignment not found.", ErrorCodes.NOT_FOUND));

        // Act
        var result = await _sut.GetMyAssignmentById(SampleId);

        // Assert
        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        var response = Assert.IsType<ApiResponse<AssignmentDetailResponse>>(notFound.Value);
        Assert.False(response.Success);
        Assert.Equal(ErrorCodes.NOT_FOUND.ToString(), response.ErrorCode);

        _serviceMock.Verify(s => s.GetMyAssignmentByIdAsync(SampleId, SampleUserId), Times.Once);
    }
}
