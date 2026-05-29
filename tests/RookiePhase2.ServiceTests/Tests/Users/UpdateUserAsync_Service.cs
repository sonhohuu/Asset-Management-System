namespace RookiePhase2.ServiceTests.Tests.Users;

public class UpdateUserAsync_Service : UserServiceTestBase
{
    [Fact]
    public async Task UpdateUser_WithValidRequest_ShouldUpdateUserSuccessfully()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var existingUser = AdminUser();

        var request = BuildRequest();

        RepoMock.Setup(x => x.GetUserByIdAsync(userId))
            .ReturnsAsync(existingUser);

        RepoMock.Setup(x => x.UpdateAsync(It.IsAny<User>()))
            .Returns(Task.CompletedTask);

        RepoMock.Setup(x => x.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        // Act
        var result = await Sut.UpdateUserAsync(userId, request);

        // Assert
        Assert.True(result.IsSuccess, result.Error);
        Assert.NotNull(result.Data);
        Assert.Null(result.Error);

        Assert.Equal(new DateTime(2002, 5, 19), result.Data.DateOfBirth);
        Assert.Equal(new DateTime(2026, 5, 25), result.Data.JoinedDate);
        Assert.Equal(Gender.Male, result.Data.Gender);
        Assert.Equal(Role.Staff, result.Data.Role);

        RepoMock.Verify(x => x.GetUserByIdAsync(userId), Times.Once);
        RepoMock.Verify(x => x.UpdateAsync(existingUser), Times.Once);
        RepoMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task UpdateUser_WhenUserNotFound_ShouldReturnFailure()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var request = BuildRequest();

        RepoMock.Setup(x => x.GetUserByIdAsync(userId))
            .ReturnsAsync((User?)null);

        // Act
        var result = await Sut.UpdateUserAsync(userId, request);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Null(result.Data);
        Assert.Equal("User not found.", result.Error);

        RepoMock.Verify(x => x.GetUserByIdAsync(userId), Times.Once);
        RepoMock.Verify(x => x.UpdateAsync(It.IsAny<User>()), Times.Never);
        RepoMock.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    private static UpdateUserRequest BuildRequest()
    {
        return new UpdateUserRequest
        {
            DateOfBirth = "19/05/2002",
            JoinedDate = "25/05/2026",
            Gender = Gender.Male,
            Type = Role.Staff
        };
    }
}