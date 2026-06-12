using System;
using System.Collections.Generic;
using System.Text;

namespace RookiePhase2.ControllerTests.Tests.ReturningRequests
{
    public class CompleteReturningRequestControllerTests
    {
        private readonly Mock<IReturningRequestService> _service = new();

        [Fact]
        public async Task CompleteRequest_WhenSuccess_ReturnsNoContent()
        {
            // Arrange
            var id = Guid.NewGuid();
            _service.Setup(s => s.CompleteRequestAsync(id)).ReturnsAsync(TResult.Success());
            var controller = new ReturningRequestsController(_service.Object);

            // Act
            var result = await controller.CompleteRequest(id);

            // Assert
            result.Should().BeOfType<NoContentResult>();
            _service.Verify(s => s.CompleteRequestAsync(id), Times.Once);
        }

        [Fact]
        public async Task CompleteRequest_WhenNotFound_ReturnsNotFoundWithApiResponse()
        {
            // Arrange
            var id = Guid.NewGuid();
            _service.Setup(s => s.CompleteRequestAsync(id))
                .ReturnsAsync(TResult.Failure("Returning request not found.", ErrorCodes.NOT_FOUND));
            var controller = new ReturningRequestsController(_service.Object);

            // Act
            var result = await controller.CompleteRequest(id);

            // Assert
            var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
            var response = notFound.Value.Should().BeOfType<ApiResponse<string>>().Subject;
            response.Success.Should().BeFalse();
            response.ErrorCode.Should().Be(ErrorCodes.NOT_FOUND.ToString());
            _service.Verify(s => s.CompleteRequestAsync(id), Times.Once);
        }

        [Fact]
        public async Task CompleteRequest_WhenBadRequest_ReturnsBadRequestWithApiResponse()
        {
            // Arrange
            var id = Guid.NewGuid();
            _service.Setup(s => s.CompleteRequestAsync(id))
                .ReturnsAsync(TResult.Failure("Invalid state", ErrorCodes.BAD_REQUEST));
            var controller = new ReturningRequestsController(_service.Object);

            // Act
            var result = await controller.CompleteRequest(id);

            // Assert
            var bad = result.Should().BeOfType<BadRequestObjectResult>().Subject;
            var response = bad.Value.Should().BeOfType<ApiResponse<string>>().Subject;
            response.Success.Should().BeFalse();
            response.ErrorCode.Should().Be(ErrorCodes.BAD_REQUEST.ToString());
            _service.Verify(s => s.CompleteRequestAsync(id), Times.Once);
        }
    }
}