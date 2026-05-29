using RookiePhase2.Contracts.Responses.Validators;
using RookiePhase2.ServiceTests.Tests.Users;
namespace RookiePhase2.ServiceTests.Tests.Users;

public class CreateUserAsync_Service : UserServiceTestBase
{
    [Fact]
    public async Task CreateUser_WithValidRequest_ShouldCreateUserSuccessfully()
    {
        // Arrange
        var request = BuildRequest();

        RepoMock.Setup(x => x.CountUsersAsync())
            .ReturnsAsync(1);

        RepoMock.Setup(x => x.CountUserContainUsernameAsync("duynv"))
            .ReturnsAsync(0);

        PasswordHasher.Setup(x => x.Hash("duynv@19/05/2002"))
            .Returns("hashed-password");

        ValidatorMock.Setup(x => x.ValidateAsync(request))
            .ReturnsAsync(new ValidatorResponse());

        User? insertedUser = null;

        RepoMock.Setup(x => x.InsertAsync(It.IsAny<User>()))
            .Callback<User>(user => insertedUser = user)
            .Returns(Task.CompletedTask);

        RepoMock.Setup(x => x.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        // Act
        var result = await Sut.CreateUser(request);

        // Assert
        Assert.True(result.IsSuccess, result.Error);
        Assert.NotNull(result.Data);
        Assert.Null(result.Error);

        Assert.NotNull(insertedUser);
        Assert.Same(insertedUser, result.Data);

        Assert.Equal("SD0002", result.Data.StaffCode);
        Assert.Equal("Duy", result.Data.FirstName);
        Assert.Equal("Nguyen Van", result.Data.LastName);
        Assert.Equal("duynv", result.Data.Username);
        Assert.Equal("hashed-password", result.Data.PasswordHashed);
        Assert.Equal(new DateTime(2002, 5, 19), result.Data.DateOfBirth);
        Assert.Equal(new DateTime(2026, 5, 25), result.Data.JoinedDate);
        Assert.Equal(Gender.Male, result.Data.Gender);
        Assert.Equal(Role.Staff, result.Data.Role);
        Assert.Equal(Location.HCM, result.Data.Location);
        Assert.False(result.Data.HasChangedPasswordFirstTime);

        RepoMock.Verify(x => x.CountUsersAsync(), Times.Once);
        RepoMock.Verify(x => x.CountUserContainUsernameAsync("duynv"), Times.Once);
        ValidatorMock.Verify(x => x.ValidateAsync(request), Times.Once);
        PasswordHasher.Verify(x => x.Hash("duynv@19/05/2002"), Times.Once);
        RepoMock.Verify(x => x.InsertAsync(It.IsAny<User>()), Times.Once);
        RepoMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    private static CreateUserRequest BuildRequest()
    {
        return new CreateUserRequest
        {
            FirstName = "Duy",
            LastName = "Nguyen Van",
            Gender = Gender.Male,
            DateOfBirth = "19/05/2002",
            JoinedDate = "25/05/2026",
            Type = Role.Staff
        };
    }
}