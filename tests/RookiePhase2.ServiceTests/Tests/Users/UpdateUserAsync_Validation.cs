namespace RookiePhase2.ServiceTests.Tests.Users;

public class UpdateUserAsync_Validation : UserServiceTestBase
{
    [Theory]
    [InlineData("", "DateOfBirth")]
    [InlineData("2002-05-19", "DateOfBirth")]
    [InlineData("19-05-2002", "DateOfBirth")]
    [InlineData("32/05/2002", "DateOfBirth")]
    public async Task UpdateUser_WithInvalidDateOfBirth_ShouldReturnFailure(
        string dateOfBirth,
        string expectedProperty)
    {
        // Arrange
        var userId = Guid.NewGuid();
        var existingUser = AdminUser();

        var request = new UpdateUserRequest
        {
            DateOfBirth = dateOfBirth,
            JoinedDate = "25/05/2026",
            Gender = Gender.Male,
            Type = Role.Staff
        };

        RepoMock.Setup(x => x.GetUserByIdAsync(userId))
            .ReturnsAsync(existingUser);

        // Act
        var result = await Sut.UpdateUserAsync(userId, request);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Null(result.Data);
        Assert.Contains(expectedProperty, result.Error);

        RepoMock.Verify(x => x.UpdateAsync(It.IsAny<User>()), Times.Never);
        RepoMock.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Theory]
    [InlineData("", "JoinedDate")]
    [InlineData("2026-05-25", "JoinedDate")]
    [InlineData("25-05-2026", "JoinedDate")]
    [InlineData("32/05/2026", "JoinedDate")]
    public async Task UpdateUser_WithInvalidJoinedDate_ShouldReturnFailure(
        string joinedDate,
        string expectedProperty)
    {
        // Arrange
        var userId = Guid.NewGuid();
        var existingUser = AdminUser();

        var request = new UpdateUserRequest
        {
            DateOfBirth = "19/05/2002",
            JoinedDate = joinedDate,
            Gender = Gender.Male,
            Type = Role.Staff
        };

        RepoMock.Setup(x => x.GetUserByIdAsync(userId))
            .ReturnsAsync(existingUser);

        // Act
        var result = await Sut.UpdateUserAsync(userId, request);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Null(result.Data);
        Assert.Contains(expectedProperty, result.Error);

        RepoMock.Verify(x => x.UpdateAsync(It.IsAny<User>()), Times.Never);
        RepoMock.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task UpdateUser_WhenUserUnder18_ShouldReturnFailure()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var existingUser = AdminUser();

        var request = new UpdateUserRequest
        {
            DateOfBirth = DateTime.Today.AddYears(-17).ToString("dd/MM/yyyy"),
            JoinedDate = "25/05/2026",
            Gender = Gender.Male,
            Type = Role.Staff
        };

        RepoMock.Setup(x => x.GetUserByIdAsync(userId))
            .ReturnsAsync(existingUser);

        // Act
        var result = await Sut.UpdateUserAsync(userId, request);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Null(result.Data);
        Assert.Contains("User is under 18. Please select a different date", result.Error);
        RepoMock.Verify(x => x.UpdateAsync(It.IsAny<User>()), Times.Never);
        RepoMock.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task UpdateUser_WithInvalidGender_ShouldReturnFailure()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var existingUser = AdminUser();

        var request = new UpdateUserRequest
        {
            DateOfBirth = "19/05/2002",
            JoinedDate = "25/05/2026",
            Gender = (Gender)999,
            Type = Role.Staff
        };

        RepoMock.Setup(x => x.GetUserByIdAsync(userId))
            .ReturnsAsync(existingUser);

        // Act
        var result = await Sut.UpdateUserAsync(userId, request);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Null(result.Data);
        Assert.Contains("Gender", result.Error);

        RepoMock.Verify(x => x.UpdateAsync(It.IsAny<User>()), Times.Never);
        RepoMock.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task UpdateUser_WithInvalidRole_ShouldReturnFailure()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var existingUser = AdminUser();

        var request = new UpdateUserRequest
        {
            DateOfBirth = "19/05/2002",
            JoinedDate = "25/05/2026",
            Gender = Gender.Male,
            Type = (Role)999
        };

        RepoMock.Setup(x => x.GetUserByIdAsync(userId))
            .ReturnsAsync(existingUser);

        // Act
        var result = await Sut.UpdateUserAsync(userId, request);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Null(result.Data);
        Assert.Contains("Type", result.Error);

        RepoMock.Verify(x => x.UpdateAsync(It.IsAny<User>()), Times.Never);
        RepoMock.Verify(x => x.SaveChangesAsync(), Times.Never);
    }
}