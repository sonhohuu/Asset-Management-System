using System;
using System.Collections.Generic;
using System.Text;

namespace RookiePhase2.ControllerTests.Tests.Assignments
{
    public class GetAssignmentByIdWithFullNameControllerTests : AssignmentControllerTestBase
    {
        [Fact]
        public async Task GetAssignmentByIdWithFullName_ReturnsOk_WhenServiceReturnsSuccess()
        {
            // Arrange
            var detail = new AssignmentDetailWithUserFullNameResponse
            {
                Id = SampleId,
                AssetId = Guid.NewGuid(),
                AssignedToUserId = Guid.NewGuid(),
                AssetCode = "LA000001",
                AssetName = "Laptop Dell XPS",
                Specification = "Spec",
                AssignedToUsername = "johndoe",
                AssignedToStaffCode = "SC001",
                AssignedToFullName = "John Doe",
                AssignedDate = new DateTime(2026, 1, 10, 18, 30, 7, 88),
                Note = "Handle with care"
            };

            ServiceMock.Setup(s => s.GetAssignmentByIdWithFullNameAsync(SampleId))
                .ReturnsAsync(TResult<AssignmentDetailWithUserFullNameResponse>.Success(detail));

            // Act
            var result = await Sut.GetAssignmentByIdWithFullNameAsync(SampleId);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<ApiResponse<AssignmentDetailWithUserFullNameResponse>>(ok.Value);
            Assert.True(response.Success);
            // The controller wraps the returned data in ApiResponse<T>.Ok, Data should be the detail object
            Assert.Same(detail, response.Data);
            ServiceMock.Verify(s => s.GetAssignmentByIdWithFullNameAsync(SampleId), Times.Once);
        }

        [Fact]
        public async Task GetAssignmentByIdWithFullName_ReturnsNotFound_WhenServiceReturnsNotFound()
        {
            // Arrange
            ServiceMock.Setup(s => s.GetAssignmentByIdWithFullNameAsync(SampleId))
                .ReturnsAsync(TResult<AssignmentDetailWithUserFullNameResponse>.Failure("Not found", ErrorCodes.NOT_FOUND));

            // Act
            var result = await Sut.GetAssignmentByIdWithFullNameAsync(SampleId);

            // Assert
            var notFound = Assert.IsType<NotFoundObjectResult>(result);
            var response = Assert.IsType<ApiResponse<AssignmentDetailWithUserFullNameResponse>>(notFound.Value);
            Assert.False(response.Success);
            Assert.Equal("NOT_FOUND", response.ErrorCode);
            ServiceMock.Verify(s => s.GetAssignmentByIdWithFullNameAsync(SampleId), Times.Once);
        }
    }
}
