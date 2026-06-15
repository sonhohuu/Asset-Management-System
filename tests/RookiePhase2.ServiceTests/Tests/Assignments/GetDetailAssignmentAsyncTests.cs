using RookiePhase2.Services.Common.Constants;
using System;
using System.Collections.Generic;
using System.Text;

namespace RookiePhase2.ServiceTests.Tests.Assignments
{
    public class GetDetailAssignmentAsyncTests : AssignmentServiceTestBase
    {
        [Fact]
        public async Task GetAssignmentByIdWithFullNameAsync_WhenAssignmentNotFound_ReturnsNotFound()
        {
            // Arrange
            AssignmentRepoMock
                .Setup(x => x.GetAssignmentByIdAsync(SampleAssignmentId))
                .ReturnsAsync((Assignment?)null);

            // Act
            var result = await Sut.GetAssignmentByIdWithFullNameAsync(SampleAssignmentId);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.ErrorCode.Should().Be(ErrorCodes.NOT_FOUND);
            result.Data.Should().BeNull();
        }

        [Fact]
        public async Task GetAssignmentByIdWithFullNameAsync_WhenAssignmentExists_ReturnsAssignmentDetail()
        {
            // Arrange
            var asset = ExistingAsset();

            var user = ExistingUser();

            var assignment = new Assignment
            {
                Id = SampleAssignmentId,
                AssetId = asset.Id,
                Asset = asset,

                AssignedToUserId = user.Id,
                AssignedToUser = user,

                AssignedDate = new DateTime(2026, 6, 12),
                Note = "Assignment note",
            };

            AssignmentRepoMock
                .Setup(x => x.GetAssignmentByIdAsync(SampleAssignmentId))
                .ReturnsAsync(assignment);

            // Act
            var result = await Sut.GetAssignmentByIdWithFullNameAsync(SampleAssignmentId);

            // Assert
            result.IsSuccess.Should().BeTrue();

            result.Data.Should().NotBeNull();

            result.Data!.Id.Should().Be(SampleAssignmentId);

            result.Data.AssetId.Should().Be(asset.Id);
            result.Data.AssetCode.Should().Be(asset.AssetCode);
            result.Data.AssetName.Should().Be(asset.AssetName);
            result.Data.Specification.Should().Be(asset.Specification);

            result.Data.AssignedToUserId.Should().Be(user.Id);
            result.Data.AssignedToUsername.Should().Be(user.Username);
            result.Data.AssignedToStaffCode.Should().Be(user.StaffCode);

            result.Data.AssignedToFullName.Should()
                .Be($"{user.FirstName} {user.LastName}");

            result.Data.AssignedDate.Should().Be(assignment.AssignedDate);
            result.Data.Note.Should().Be(assignment.Note);
        }
    }
}
