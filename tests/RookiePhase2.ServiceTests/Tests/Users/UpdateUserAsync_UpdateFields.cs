
namespace RookiePhase2.ServiceTests.Tests.Users;

public class UpdateUserAsync_UpdateFields : UserServiceTestBase
{
    [Fact]
    public async Task UpdateUser_ShouldOnlyUpdateAllowedFields()
    {
        // Arrange
        var userId = Guid.NewGuid();

        var existingUser = new User
        {
            Id = userId,
            StaffCode = "SD0001",
            FirstName = "OldFirst",
            LastName = "OldLast",
            Username = "oldusername",
            PasswordHashed = "old-hash",
            DateOfBirth = new DateTime(1990, 1, 1),
            JoinedDate = new DateTime(2020, 1, 1),
            Gender = Gender.Female,
            Role = Role.Admin,
            Location = Location.HCM,
            HasChangedPasswordFirstTime = true
        };

        var request = new UpdateUserRequest
        {
            DateOfBirth = "19/05/2002",
            JoinedDate = "25/05/2026",
            Gender = Gender.Male,
            Type = Role.Staff
        };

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

        Assert.Equal("SD0001", result.Data.StaffCode);
        Assert.Equal("OldFirst", result.Data.FirstName);
        Assert.Equal("OldLast", result.Data.LastName);
        Assert.Equal("oldusername", result.Data.Username);
        Assert.Equal("old-hash", result.Data.PasswordHashed);

        Assert.Equal(new DateTime(2002, 5, 19), result.Data.DateOfBirth);
        Assert.Equal(new DateTime(2026, 5, 25), result.Data.JoinedDate);
        Assert.Equal(Gender.Male, result.Data.Gender);
        Assert.Equal(Role.Staff, result.Data.Role);
    }
}