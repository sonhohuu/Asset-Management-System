using RookiePhase2.Contracts.Requests.Assignments;
using System;
using System.Collections.Generic;
using System.Text;

namespace RookiePhase2.ControllerTests.Tests.Assignments
{
    public class CreateAssignmentControllerTests : AssignmentControllerTestBase
    {
        [Fact]
        public async Task CreateAssignment_WhenSuccess_ReturnsOk()
        {
            // Arrange
            var request = new CreateAssignmentRequest
            {
                AssetId = Guid.NewGuid(),
                AssignedToUserId = Guid.NewGuid(),
                AssignedDate = DateTime.UtcNow,
                Note = "note"
            };

            ServiceMock.Setup(s => s.CreateAssignmentAsync(request))
                .ReturnsAsync(TResult.Success());

            // Act
            var result = await Sut.CreateAssignment(request, CancellationToken.None);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<ApiResponse<object>>(ok.Value);
            Assert.True(response.Success);
            Assert.Equal("Operation completed successfully", response.Message);
            ServiceMock.Verify(s => s.CreateAssignmentAsync(request), Times.Once);
        }

        [Fact]
        public async Task CreateAssignment_WhenNotFound_ReturnsNotFound()
        {
            // Arrange
            var request = new CreateAssignmentRequest
            {
                AssetId = Guid.NewGuid(),
                AssignedToUserId = Guid.NewGuid(),
                AssignedDate = DateTime.UtcNow,
                Note = "note"
            };

            ServiceMock.Setup(s => s.CreateAssignmentAsync(It.IsAny<CreateAssignmentRequest>()))
                .ReturnsAsync(TResult.Failure("Asset not found", ErrorCodes.NOT_FOUND));

            // Act
            var result = await Sut.CreateAssignment(request, CancellationToken.None);

            // Assert
            var notFound = Assert.IsType<NotFoundObjectResult>(result);
            var response = Assert.IsType<ApiResponse<object>>(notFound.Value);
            Assert.False(response.Success);
            Assert.Equal("NOT_FOUND", response.ErrorCode);
            ServiceMock.Verify(s => s.CreateAssignmentAsync(It.IsAny<CreateAssignmentRequest>()), Times.Once);
        }

        [Fact]
        public async Task CreateAssignment_WhenBadRequest_ReturnsBadRequest()
        {
            // Arrange
            var request = new CreateAssignmentRequest
            {
                AssetId = Guid.NewGuid(),
                AssignedToUserId = Guid.NewGuid(),
                AssignedDate = DateTime.UtcNow,
                Note = "note"
            };

            ServiceMock.Setup(s => s.CreateAssignmentAsync(It.IsAny<CreateAssignmentRequest>()))
                .ReturnsAsync(TResult.Failure("Invalid state", ErrorCodes.BAD_REQUEST));

            // Act
            var result = await Sut.CreateAssignment(request, CancellationToken.None);

            // Assert
            var bad = Assert.IsType<BadRequestObjectResult>(result);
            var response = Assert.IsType<ApiResponse<object>>(bad.Value);
            Assert.False(response.Success);
            Assert.Equal("BAD_REQUEST", response.ErrorCode);
            ServiceMock.Verify(s => s.CreateAssignmentAsync(It.IsAny<CreateAssignmentRequest>()), Times.Once);
        }
    }
}