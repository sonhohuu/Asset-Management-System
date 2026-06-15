using RookiePhase2.Contracts.Requests.Assignments;
using RookiePhase2.Services.Common.Constants;
using System;
using System.Collections.Generic;
using System.Text;

namespace RookiePhase2.ServiceTests.Tests.Assignments
{
    public class GetAssetHistoryAssignmentAsyncTests : AssignmentServiceTestBase
    {
        [Fact]
        public async Task GetAssetHistoryAssignmentsAsync_WhenAssetNotFound_ReturnsNotFound()
        {
            // Arrange
            var request = new GetAssignmentsByAssetIdRequest
            {
                AssetId = SampleAssetId,
                Page = 1,
                PageSize = 10
            };

            AssetRepoMock
                .Setup(x => x.GetAssetByIdAsync(request.AssetId))
                .ReturnsAsync((Asset?)null);

            // Act
            var result = await Sut.GetAssetHistoryAssignmentsAsync(request);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.ErrorCode.Should().Be(ErrorCodes.NOT_FOUND);
            result.Data.Should().BeNull();
        }

        [Fact]
        public async Task GetAssetHistoryAssignmentsAsync_WhenAssetExists_ReturnsAssignmentHistory()
        {
            // Arrange
            var request = new GetAssignmentsByAssetIdRequest
            {
                AssetId = SampleAssetId,
                Page = 1,
                PageSize = 10
            };

            var asset = ExistingAsset();

            AssetRepoMock
                .Setup(x => x.GetAssetByIdAsync(request.AssetId))
                .ReturnsAsync(asset);

            var assignedToUser = ExistingUser();

            var assignedByUser = ExistingUser(AdminUserId);

            assignedByUser.Username = "admin";

            var assignments = new Paginate<Assignment>
            {
                Page = 1,
                Size = 10,
                Total = 1,
                TotalPages = 1,
                Items =
                [
                    new Assignment
                {
                    Id = SampleAssignmentId,
                    AssignedToUser = assignedToUser,
                    AssignedByUser = assignedByUser,
                    AssignedDate = new DateTime(2026, 6, 12),
                    ReturnedDate = new DateTime(2026, 6, 15),
                    State = AssignmentState.Returned
                }
                ]
            };

            AssignmentRepoMock
                .Setup(x => x.GetAssignmentsByAssetIdAsync(
                    request.AssetId,
                    It.IsAny<List<AssignmentState>>(),
                    true,
                    request.Page,
                    request.PageSize))
                .ReturnsAsync(assignments);

            // Act
            var result = await Sut.GetAssetHistoryAssignmentsAsync(request);

            // Assert
            result.IsSuccess.Should().BeTrue();

            result.Data.Should().NotBeNull();

            result.Data!.Page.Should().Be(1);
            result.Data.Size.Should().Be(10);
            result.Data.Total.Should().Be(1);
            result.Data.TotalPages.Should().Be(1);

            result.Data.Items.Should().HaveCount(1);

            var item = result.Data.Items.Single();

            item.Id.Should().Be(SampleAssignmentId);
            item.AssignedTo.Should().Be(assignedToUser.Username);
            item.AssignedBy.Should().Be(assignedByUser.Username);

            item.AssignedDate.Kind.Should().Be(DateTimeKind.Utc);
            item.ReturnedDate!.Value.Kind.Should().Be(DateTimeKind.Utc);

            AssignmentRepoMock.Verify(
                x => x.GetAssignmentsByAssetIdAsync(
                    request.AssetId,
                    It.Is<List<AssignmentState>>(s =>
                        s.Contains(AssignmentState.Returned) &&
                        s.Contains(AssignmentState.Accepted)),
                    true,
                    request.Page,
                    request.PageSize),
                Times.Once);
        }
    }
}
