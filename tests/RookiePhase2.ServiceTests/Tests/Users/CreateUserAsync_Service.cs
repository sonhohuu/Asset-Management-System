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

        RepoMock.Setup(x => x.GetLastestUserByStaffCodeAsync())
            .ReturnsAsync(1);

        RepoMock.Setup(x => x.CountUserContainUsernameAsync("duynv"))
            .ReturnsAsync(0);

        PasswordHasher.Setup(x => x.Hash("duynv@19052002"))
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

        RepoMock.Verify(x => x.CountUserContainUsernameAsync("duynv"), Times.Once);
        ValidatorMock.Verify(x => x.ValidateAsync(request), Times.Once);
        PasswordHasher.Verify(x => x.Hash("duynv@19052002"), Times.Once);
        RepoMock.Verify(x => x.InsertAsync(It.IsAny<User>()), Times.Once);
        RepoMock.Verify(x => x.SaveChangesAsync(), Times.Once);
        RepoMock.Verify(x => x.GetLastestUserByStaffCodeAsync(), Times.Once);
    }


    [Theory]
    [InlineData("Duy", "Nguyen Le Tran", 0, 0, "duynlt", "duynlt@19052002", "SD0001")]
    [InlineData("Duy", "Nguyễn Long Tuấn", 1, 1, "duynlt1", "duynlt1@19052002", "SD0002")]

    [InlineData("Duy", "Nguyen Le", 0, 2, "duynl", "duynl@19052002", "SD0003")]
    [InlineData("Duy", "Nguyễn Long", 1, 3, "duynl1", "duynl1@19052002", "SD0004")]

    [InlineData("Duy", "Nguyen", 0, 4, "duyn", "duyn@19052002", "SD0005")]
    [InlineData("Duy", "Nguyễn", 1, 5, "duyn1", "duyn1@19052002", "SD0006")]
    public async Task CreateUser_Should_Generate_Username_Password_And_StaffCode_Correctly(
    string firstName,
    string lastName,
    int existingUsernameCount,
    int currentStaffNumber,
    string expectedUsername,
    string expectedPassword,
    string expectedStaffCode)
    {
        // Arrange
        var request = new CreateUserRequest
        {
            FirstName = firstName,
            LastName = lastName,
            DateOfBirth = "19/5/2002",
            JoinedDate = "25/5/2026",
            Gender = Gender.Male,
            Type = Role.Staff
        };

        RepoMock
            .Setup(x => x.CountUserContainUsernameAsync(It.IsAny<string>()))
            .ReturnsAsync(existingUsernameCount);

        RepoMock
            .Setup(x => x.GetLastestUserByStaffCodeAsync())
            .ReturnsAsync(currentStaffNumber);

        PasswordHasher
            .Setup(x => x.Hash(It.IsAny<string>()))
            .Returns((string password) => password);

        ValidatorMock
            .Setup(x => x.ValidateAsync(request))
            .ReturnsAsync(new ValidatorResponse());

        User? insertedUser = null;

        RepoMock
            .Setup(x => x.InsertAsync(It.IsAny<User>()))
            .Callback<User>(user => insertedUser = user)
            .Returns(Task.CompletedTask);

        RepoMock
            .Setup(x => x.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        // Act
        var result = await Sut.CreateUser(request);

        // Assert
        Assert.True(result.IsSuccess, result.Error);

        Assert.NotNull(insertedUser);

        Assert.Equal(expectedUsername, insertedUser!.Username);
        Assert.Equal(expectedPassword, insertedUser.PasswordHashed);
        Assert.Equal(expectedStaffCode, insertedUser.StaffCode);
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