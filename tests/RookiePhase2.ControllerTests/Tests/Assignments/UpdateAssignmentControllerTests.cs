using RookiePhase2.Contracts.Requests.Assignments;
using RookiePhase2.Services.Common.Constants;
using RookiePhase2.Services.Common.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace RookiePhase2.ControllerTests.Tests.Assignments
{
    public class UpdateAssignmentControllerTests : AssignmentControllerTestBase
    {
        [Fact]
        public async Task UpdateAssignment_ReturnsOk_WhenServiceReturnsSuccess()
        {
            // Arrange
            var id = SampleId;
            var request = new UpdateAssignmentRequest
            {
                AssetId = Guid.NewGuid(),
                AssignedToUserId = Guid.NewGuid(),
                AssignedDate = new DateTime(2026, 2, 2),
                Note = "Updated note"
            };

            ServiceMock.Setup(s => s.UpdateAssignmentAsync(It.Is<UpdateAssignmentRequest>(r =>
                r.Id == id &&
                r.AssetId == request.AssetId &&
                r.AssignedToUserId == request.AssignedToUserId &&
                r.AssignedDate == request.AssignedDate &&
                r.Note == request.Note)))
                .ReturnsAsync(TResult.Success());

            // Act
            var result = await Sut.UpdateAssignment(id, request);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<ApiResponse<object>>(ok.Value);
            Assert.True(response.Success);
            Assert.Equal("Operation completed successfully", response.Message);
            ServiceMock.Verify(s => s.UpdateAssignmentAsync(It.IsAny<UpdateAssignmentRequest>()), Times.Once);
        }

        [Fact]
        public async Task UpdateAssignment_ReturnsNotFound_WhenServiceReturnsNotFound()
        {
            // Arrange
            var id = SampleId;
            var request = new UpdateAssignmentRequest
            {
                AssetId = Guid.NewGuid(),
                AssignedToUserId = Guid.NewGuid(),
                AssignedDate = DateTime.UtcNow,
                Note = "note"
            };

            ServiceMock.Setup(s => s.UpdateAssignmentAsync(It.IsAny<UpdateAssignmentRequest>()))
                .ReturnsAsync(TResult.Failure("Assignment not found", ErrorCodes.NOT_FOUND));

            // Act
            var result = await Sut.UpdateAssignment(id, request);

            // Assert
            var notFound = Assert.IsType<NotFoundObjectResult>(result);
            var response = Assert.IsType<ApiResponse<object>>(notFound.Value);
            Assert.False(response.Success);
            Assert.Equal("NOT_FOUND", response.ErrorCode);
            ServiceMock.Verify(s => s.UpdateAssignmentAsync(It.IsAny<UpdateAssignmentRequest>()), Times.Once);
        }

        [Fact]
        public async Task UpdateAssignment_ReturnsBadRequest_WhenServiceReturnsBadRequest()
        {
            // Arrange
            var id = SampleId;
            var request = new UpdateAssignmentRequest
            {
                AssetId = Guid.NewGuid(),
                AssignedToUserId = Guid.NewGuid(),
                AssignedDate = DateTime.UtcNow,
                Note = "note"
            };

            ServiceMock.Setup(s => s.UpdateAssignmentAsync(It.IsAny<UpdateAssignmentRequest>()))
                .ReturnsAsync(TResult.Failure("Invalid state", ErrorCodes.BAD_REQUEST));

            // Act
            var result = await Sut.UpdateAssignment(id, request);

            // Assert
            var bad = Assert.IsType<BadRequestObjectResult>(result);
            var response = Assert.IsType<ApiResponse<object>>(bad.Value);
            Assert.False(response.Success);
            Assert.Equal("BAD_REQUEST", response.ErrorCode);
            ServiceMock.Verify(s => s.UpdateAssignmentAsync(It.IsAny<UpdateAssignmentRequest>()), Times.Once);
        }
    }
}
