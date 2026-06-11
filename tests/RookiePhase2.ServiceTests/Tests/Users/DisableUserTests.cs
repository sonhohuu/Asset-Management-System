using RookiePhase2.Services.Common.Constants;

namespace RookiePhase2.ServiceTests.Tests.Users;

public class DisableUserTests : UserServiceTestBase
{
    [Fact]
    public async Task DisableUser_WhenUserNotFound_ShouldReturnFailure()
    {
        // Arrange
        RepoMock
            .Setup(x => x.GetUserByIdAsync(SampleId))
            .ReturnsAsync((User?)null);

        // Act
        var result = await Sut.DisableUser(SampleId);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("User not found.", result.Error);
        Assert.Equal(ErrorCodes.NOT_FOUND, result.ErrorCode);

        RepoMock.Verify(x => x.GetUserByIdAsync(SampleId), Times.Once);
        RepoMock.Verify(x => x.DeleteAsync(It.IsAny<User>()), Times.Never);
        RepoMock.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task DisableUser_WhenDisablingSelf_ShouldReturnFailure()
    {
        // Arrange
        var user = ExistingUser();
        user.Id = AdminId; // same as CurrentUserMock default

        RepoMock
            .Setup(x => x.GetUserByIdAsync(AdminId))
            .ReturnsAsync(user);

        // Act
        var result = await Sut.DisableUser(AdminId);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("User can't disable yourself", result.Error);
        Assert.Equal(ErrorCodes.BAD_REQUEST, result.ErrorCode);

        RepoMock.Verify(x => x.GetUserByIdAsync(AdminId), Times.Once);
        RepoMock.Verify(x => x.DeleteAsync(It.IsAny<User>()), Times.Never);
        RepoMock.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task DisableUser_WhenUserHasActiveAssignments_ShouldReturnFailure()
    {
        // Arrange
        var user = ExistingUser();
        user.AssignmentsReceived = new List<Assignment>
        {
            new() { State = AssignmentState.Accepted },
            new() { State = AssignmentState.WaitingForAcceptance },
        };

        RepoMock
            .Setup(x => x.GetUserByIdAsync(SampleId))
            .ReturnsAsync(user);

        // Act
        var result = await Sut.DisableUser(SampleId);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("Cannot disable user with valid assignments", result.Error);
        Assert.Equal(ErrorCodes.BAD_REQUEST, result.ErrorCode);

        RepoMock.Verify(x => x.GetUserByIdAsync(SampleId), Times.Once);
        RepoMock.Verify(x => x.DeleteAsync(It.IsAny<User>()), Times.Never);
        RepoMock.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task DisableUser_WhenAllAssignmentsDeclinedOrReturned_ShouldDeleteAndReturnSuccess()
    {
        // Arrange
        var user = ExistingUser();
        user.AssignmentsReceived = new List<Assignment>
        {
            new() { State = AssignmentState.Declined },
            new() { State = AssignmentState.Returned },
        };

        RepoMock
            .Setup(x => x.GetUserByIdAsync(SampleId))
            .ReturnsAsync(user);

        RepoMock
            .Setup(x => x.DeleteAsync(user))
            .Returns(Task.CompletedTask);

        RepoMock
            .Setup(x => x.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        // Act
        var result = await Sut.DisableUser(SampleId);

        // Assert
        Assert.True(result.IsSuccess);

        RepoMock.Verify(x => x.GetUserByIdAsync(SampleId), Times.Once);
        RepoMock.Verify(x => x.DeleteAsync(user), Times.Once);
        RepoMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task DisableUser_WhenUserHasNoAssignments_ShouldDeleteAndReturnSuccess()
    {
        // Arrange
        var user = ExistingUser(); // AssignmentsReceived = empty list by default

        RepoMock
            .Setup(x => x.GetUserByIdAsync(SampleId))
            .ReturnsAsync(user);

        RepoMock
            .Setup(x => x.DeleteAsync(user))
            .Returns(Task.CompletedTask);

        RepoMock
            .Setup(x => x.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        // Act
        var result = await Sut.DisableUser(SampleId);

        // Assert
        Assert.True(result.IsSuccess);

        RepoMock.Verify(x => x.GetUserByIdAsync(SampleId), Times.Once);
        RepoMock.Verify(x => x.DeleteAsync(user), Times.Once);
        RepoMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }
}
