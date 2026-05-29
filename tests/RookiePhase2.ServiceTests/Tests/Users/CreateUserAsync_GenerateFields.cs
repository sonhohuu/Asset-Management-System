using RookiePhase2.Contracts.Responses.Validators;
using RookiePhase2.ServiceTests.Tests.Users;
namespace RookiePhase2.ServiceTests.Tests.Users;

public class CreateUserAsync_GenerateFields : UserServiceTestBase
{
    [Fact]
    public async Task CreateUser_WhenUsernameNotExists_ShouldUseBaseUsername()
    {
        // Arrange
        var request = BuildRequest(
            firstName: "Duy",
            lastName: "Nguyen Van");

        RepoMock.Setup(x => x.CountUsersAsync()).ReturnsAsync(0);

        RepoMock
            .Setup(x => x.CountUserContainUsernameAsync("duynv"))
            .ReturnsAsync(0);

        PasswordHasher
            .Setup(x => x.Hash("duynv@19/05/2002"))
            .Returns("hashed-password");

        ValidatorMock
            .Setup(x => x.ValidateAsync(request))
            .ReturnsAsync(new ValidatorResponse());

        RepoMock
            .Setup(x => x.InsertAsync(It.IsAny<User>()))
            .Returns(Task.CompletedTask);

        RepoMock
            .Setup(x => x.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        // Act
        var result = await Sut.CreateUser(request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);
        Assert.Equal("duynv", result.Data.Username);

        RepoMock.Verify(x => x.CountUserContainUsernameAsync("duynv"), Times.Once);
    }

    [Fact]
    public async Task CreateUser_WhenUsernameExists_ShouldAppendCount()
    {
        // Arrange
        var request = BuildRequest(
            firstName: "Duy",
            lastName: "Nguyen Van");

        RepoMock.Setup(x => x.CountUsersAsync()).ReturnsAsync(0);

        RepoMock
            .Setup(x => x.CountUserContainUsernameAsync("duynv"))
            .ReturnsAsync(2);

        PasswordHasher
            .Setup(x => x.Hash("duynv2@19/05/2002"))
            .Returns("hashed-password");

        ValidatorMock
            .Setup(x => x.ValidateAsync(request))
            .ReturnsAsync(new ValidatorResponse());

        RepoMock
            .Setup(x => x.InsertAsync(It.IsAny<User>()))
            .Returns(Task.CompletedTask);

        RepoMock
            .Setup(x => x.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        // Act
        var result = await Sut.CreateUser(request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);

        Assert.Equal("duynv2", result.Data.Username);
        Assert.Equal("hashed-password", result.Data.PasswordHashed);

        RepoMock.Verify(x => x.CountUserContainUsernameAsync("duynv"), Times.Once);
        PasswordHasher.Verify(x => x.Hash("duynv2@19/05/2002"), Times.Once);
    }

    [Fact]
    public async Task CreateUser_WhenNameHasValidSingleSpaces_ShouldGenerateUsernameFromInitials()
    {
        var request = BuildRequest(
            firstName: "Duy",
            lastName: "Nguyen Van");

        RepoMock.Setup(x => x.CountUsersAsync()).ReturnsAsync(0);

        RepoMock
            .Setup(x => x.CountUserContainUsernameAsync("duynv"))
            .ReturnsAsync(0);

        PasswordHasher
            .Setup(x => x.Hash("duynv@19/05/2002"))
            .Returns("hashed-password");

        ValidatorMock
            .Setup(x => x.ValidateAsync(request))
            .ReturnsAsync(new ValidatorResponse());

        RepoMock.Setup(x => x.InsertAsync(It.IsAny<User>()))
            .Returns(Task.CompletedTask);

        RepoMock.Setup(x => x.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        var result = await Sut.CreateUser(request);

        Assert.True(result.IsSuccess, result.Error);
        Assert.NotNull(result.Data);
        Assert.Equal("duynv", result.Data.Username);
    }

    [Fact]
    public async Task CreateUser_WhenNameHasUppercase_ShouldGenerateLowercaseUsername()
    {
        // Arrange
        var request = BuildRequest(
            firstName: "DUY",
            lastName: "NGUYEN VAN");

        RepoMock.Setup(x => x.CountUsersAsync()).ReturnsAsync(0);

        RepoMock
            .Setup(x => x.CountUserContainUsernameAsync("duynv"))
            .ReturnsAsync(0);

        PasswordHasher
            .Setup(x => x.Hash("duynv@19/05/2002"))
            .Returns("hashed-password");

        ValidatorMock
            .Setup(x => x.ValidateAsync(request))
            .ReturnsAsync(new ValidatorResponse());

        RepoMock
            .Setup(x => x.InsertAsync(It.IsAny<User>()))
            .Returns(Task.CompletedTask);

        RepoMock
            .Setup(x => x.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        // Act
        var result = await Sut.CreateUser(request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);

        Assert.Equal("duynv", result.Data.Username);

        RepoMock.Verify(x => x.CountUserContainUsernameAsync("duynv"), Times.Once);
    }

    private static CreateUserRequest BuildRequest(
        string firstName = "Duy",
        string lastName = "Nguyen Van",
        string dateOfBirth = "19/05/2002",
        string joinedDate = "25/05/2026",
        Gender gender = Gender.Male,
        Role role = Role.Staff)
    {
        return new CreateUserRequest
        {
            FirstName = firstName,
            LastName = lastName,
            DateOfBirth = dateOfBirth,
            JoinedDate = joinedDate,
            Gender = gender,
            Type = role
        };
    }
}