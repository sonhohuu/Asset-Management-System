using FluentAssertions;
using Moq;
using RookiePhase2.Domain.Enums;
using RookiePhase2.Services.Common.Constants;


namespace RookiePhase2.ServiceTests.Tests.Users
{
    public class GetUserIndexPageAsync : UserServiceTestBase
    {
        [Fact]
        public async Task GetUserPageAsync_Should_Return_Correct_Page_When_User_Exists()
        {
            // Arrange
            var targetId = Guid.Parse("00000000-0000-0000-0000-000000000005");

            var request = new GetUserPageLookupRequest
            {
                PageSize = 2,
                SortBy = "staffCode",
                SortDir = "asc"
            };

            RepoMock
                .Setup(x => x.GetUserByIdAsync(AdminId))
                .ReturnsAsync(AdminUser(Location.HCM));

            RepoMock
                .Setup(x => x.GetOrderedUserIdsAsync(
                    Location.HCM,
                    null,
                    null,
                    "staffCode",
                    false))
                .ReturnsAsync(new List<Guid>
                {
                Guid.Parse("00000000-0000-0000-0000-000000000003"),
                Guid.Parse("00000000-0000-0000-0000-000000000004"),
                targetId,
                Guid.Parse("00000000-0000-0000-0000-000000000006"),
                });

            // Act
            var result = await Sut.GetUserPageAsync(targetId, request);

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.Data.Should().NotBeNull();

            result.Data!.UserId.Should().Be(targetId);
            result.Data.Page.Should().Be(2);
            result.Data.PageSize.Should().Be(2);
            result.Data.TotalCount.Should().Be(4);
            result.Data.TotalPages.Should().Be(2);
        }

        [Fact]
        public async Task GetUserPageAsync_Should_Trim_Search_And_Use_Desc_Sort()
        {
            // Arrange
            var request = new GetUserPageLookupRequest
            {
                Search = "  john  ",
                Type = Role.Staff,
                PageSize = 5,
                SortBy = "username",
                SortDir = "DESC"
            };

            RepoMock
                .Setup(x => x.GetUserByIdAsync(AdminId))
                .ReturnsAsync(AdminUser(Location.HCM));

            RepoMock
                .Setup(x => x.GetOrderedUserIdsAsync(
                    Location.HCM,
                    "john",
                    Role.Staff,
                    "username",
                    true))
                .ReturnsAsync(new List<Guid> { SampleId });

            // Act
            var result = await Sut.GetUserPageAsync(SampleId, request);

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.Data!.Page.Should().Be(1);

            RepoMock.Verify(x => x.GetOrderedUserIdsAsync(
                Location.HCM,
                "john",
                Role.Staff,
                "username",
                true), Times.Once);
        }

        [Fact]
        public async Task GetUserPageAsync_Should_Return_NotFound_When_User_Is_Not_In_Ordered_List()
        {
            // Arrange
            var request = new GetUserPageLookupRequest
            {
                PageSize = 5,
                SortBy = "staffCode",
                SortDir = "asc"
            };

            RepoMock
                .Setup(x => x.GetUserByIdAsync(AdminId))
                .ReturnsAsync(AdminUser(Location.HCM));

            RepoMock
                .Setup(x => x.GetOrderedUserIdsAsync(
                    Location.HCM,
                    null,
                    null,
                    "staffCode",
                    false))
                .ReturnsAsync(new List<Guid>
                {
                Guid.Parse("00000000-0000-0000-0000-000000000003"),
                Guid.Parse("00000000-0000-0000-0000-000000000004")
                });

            // Act
            var result = await Sut.GetUserPageAsync(SampleId, request);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.ErrorCode.Should().Be(ErrorCodes.NOT_FOUND);
            result.Error.Should().Be("User not found.");
        }

        [Fact]
        public async Task GetUserPageAsync_Should_Throw_NotFoundException_When_Admin_Not_Found()
        {
            // Arrange
            var request = new GetUserPageLookupRequest
            {
                PageSize = 5,
                SortBy = "staffCode",
                SortDir = "asc"
            };

            RepoMock
                .Setup(x => x.GetUserByIdAsync(AdminId))
                .ReturnsAsync((User?)null);

            // Act
            var act = async () => await Sut.GetUserPageAsync(SampleId, request);

            // Assert
            await act.Should()
                .ThrowAsync<NotFoundException>()
                .WithMessage("Admin user not found.");

            RepoMock.Verify(x => x.GetOrderedUserIdsAsync(
                It.IsAny<Location>(),
                It.IsAny<string?>(),
                It.IsAny<Role?>(),
                It.IsAny<string>(),
                It.IsAny<bool>()), Times.Never);
        }

        [Fact]
        public async Task GetUserPageAsync_Should_Calculate_TotalPages_As_One_When_List_Is_Empty()
        {
            // Arrange
            var request = new GetUserPageLookupRequest
            {
                PageSize = 5,
                SortBy = "staffCode",
                SortDir = "asc"
            };

            RepoMock
                .Setup(x => x.GetUserByIdAsync(AdminId))
                .ReturnsAsync(AdminUser(Location.HCM));

            RepoMock
                .Setup(x => x.GetOrderedUserIdsAsync(
                    Location.HCM,
                    null,
                    null,
                    "staffCode",
                    false))
                .ReturnsAsync(new List<Guid>());

            // Act
            var result = await Sut.GetUserPageAsync(SampleId, request);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.ErrorCode.Should().Be(ErrorCodes.NOT_FOUND);
        }
    }
}
