using RookiePhase2.Contracts.Responses.Validators;
using RookiePhase2.ServiceTests.Tests.Users;
using System.Globalization;
namespace RookiePhase2.ServiceTests.Tests.Users;
using System.Globalization;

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
            .Setup(x => x.Hash("duynv@19052002"))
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
            .Setup(x => x.Hash("duynv2@19052002"))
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
        PasswordHasher.Verify(x => x.Hash("duynv2@19052002"), Times.Once);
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
            .Setup(x => x.Hash("duynv@19052002"))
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


    [Theory]
    [InlineData("Duy", "Nguyen", "20/04/2002", "26/05/2026")]
    [InlineData("An", "Le", "01/01/2000", "16/03/2026")]
    [InlineData("Binh", "Tran", "15/08/1998", "20/08/2025")]
    public async Task CreateUserAsync_Should_Return_Success(
    string firstName,
    string lastName,
    string dob,
    string joinedDate)
    {
        // Arrange
        var request = new CreateUserRequest
        {
            FirstName = firstName,
            LastName = lastName,
            DateOfBirth = dob,
            JoinedDate = joinedDate,
            Gender = Gender.Male,
            Type = Role.Staff
        };
        RepoMock
            .Setup(x => x.CountUserContainUsernameAsync(It.IsAny<string>()))
            .ReturnsAsync(0);

        RepoMock
            .Setup(x => x.GetLastestUserByStaffCodeAsync())
            .ReturnsAsync(1);

        PasswordHasher
            .Setup(x => x.Hash(It.IsAny<string>()))
            .Returns("hashed-password");

        RepoMock
            .Setup(x => x.InsertAsync(It.IsAny<User>()))
            .Returns(Task.CompletedTask);

        RepoMock
            .Setup(x => x.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        // Act
        var result = await Sut.CreateUser(request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();

        result.Data!.FirstName.Should().Be(firstName);
        result.Data.LastName.Should().Be(lastName);

         RepoMock.Verify(
            x => x.InsertAsync(It.IsAny<User>()),
            Times.Once);

        RepoMock.Verify(
            x => x.SaveChangesAsync(),
            Times.Once);
    }

    [Theory]
    [InlineData("Duy", "Nguyen Lê", "1/4/2002", "duynl", "duynl@01042002")]
    [InlineData("An", "Le Van", "20/4/2002", "anlv", "anlv@20042002")]
    [InlineData("Binh", "Tran Minh Duc", "02/04/2002", "binhtmd", "binhtmd@02042002")]
    [InlineData("Đức", "Nguyễn Văn", "2/04/2002", "ducnv", "ducnv@02042002")]
    [InlineData("Đức", "Nguyễn", "2/04/2002", "ducn", "ducn@02042002")]
    public async Task CreateUser_Should_Generate_Username_And_Password_Correctly(
        string firstName,
        string lastName,
        string dateOfBirth,
        string expectedUsername,
        string expectedPassword)
    {
        // Arrange
        var request = new CreateUserRequest
        {
            FirstName = firstName,
            LastName = lastName,
            DateOfBirth = dateOfBirth,
            JoinedDate = "26/05/2026",
            Gender = Gender.Male,
            Type = Role.Staff
        };
        RepoMock
            .Setup(x => x.CountUserContainUsernameAsync(It.IsAny<string>()))
            .ReturnsAsync(0);

        RepoMock
            .Setup(x => x.GetLastestUserByStaffCodeAsync())
            .ReturnsAsync(0);

        string? actualPasswordBeforeHash = null;

        PasswordHasher
            .Setup(x => x.Hash(It.IsAny<string>()))
            .Callback<string>(password => actualPasswordBeforeHash = password)
            .Returns("hashed-password");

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
        result.IsSuccess.Should().BeTrue();

        insertedUser.Should().NotBeNull();
        insertedUser!.Username.Should().Be(expectedUsername);

        actualPasswordBeforeHash.Should().Be(expectedPassword);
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