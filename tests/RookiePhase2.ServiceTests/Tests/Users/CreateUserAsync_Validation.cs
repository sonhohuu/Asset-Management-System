using RookiePhase2.Services.Common.Constants;
using RookiePhase2.ServiceTests.Tests.Users;

namespace RookiePhase2.ServiceTests.Tests.Users;

public class CreateUserAsync_Validation : UserServiceTestBase
{
    [Theory]
    [InlineData("", "Nguyen", "First Name is required.")]
    [InlineData("Duy123", "Nguyen", "First name must not contain numbers, special characters or more than 2 adjacent spaces.")]
    [InlineData("Duy@", "Nguyen", "First name must not contain numbers, special characters or more than 2 adjacent spaces.")]
    [InlineData("Duy  Anh", "Nguyen", "First name must not contain numbers, special characters or more than 2 adjacent spaces.")]
    [InlineData("Duy ", "Nguyen", "First name must not contain numbers, special characters or more than 2 adjacent spaces.")]
    [InlineData("Duy", "", "Last Name is required.")]
    [InlineData("Duy", "Nguyen123", "Last name must not contain numbers, special characters or more than 2 adjacent spaces.")]
    [InlineData("Duy", "Nguyen@", "Last name must not contain numbers, special characters or more than 2 adjacent spaces.")]
    [InlineData("Duy", "Nguyen  Van", "Last name must not contain numbers, special characters or more than 2 adjacent spaces.")]
    [InlineData("Duy", "Nguyen ", "Last name must not contain numbers, special characters or more than 2 adjacent spaces.")]
    public async Task CreateUser_WithInvalidName_ShouldReturnFailure(
        string firstName,
        string lastName,
        string expectedMessage)
    {
        // Arrange
        var request = BuildRequest(firstName: firstName, lastName: lastName);

        // Act
        var result = await Sut.CreateUser(request);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains(expectedMessage, result.Error);
        RepoMock.Verify(x => x.InsertAsync(It.IsAny<User>()), Times.Never);
        RepoMock.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Theory]
    [InlineData("", "Date of Birth is required")]
    [InlineData("2002-05-19", "Date of Birth must be in format dd/MM/yyyy")]
    [InlineData("19-05-2002", "Date of Birth must be in format dd/MM/yyyy")]
    [InlineData("32/05/2002", "Date of Birth must be in format dd/MM/yyyy")]
    public async Task CreateUser_WithInvalidDateOfBirth_ShouldReturnFailure(
        string dateOfBirth,
        string expectedMessage)
    {
        // Arrange
        var request = BuildRequest(dob: dateOfBirth);

        // Act
        var result = await Sut.CreateUser(request);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains(expectedMessage, result.Error);

        RepoMock.Verify(x => x.InsertAsync(It.IsAny<User>()), Times.Never);
        RepoMock.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Theory]
    [InlineData("", "Joined Date is required")]
    [InlineData("2026-05-25", "Joined Date must be in format dd/MM/yyyy")]
    [InlineData("25-05-2026", "Joined Date must be in format dd/MM/yyyy")]
    [InlineData("32/05/2026", "Joined Date must be in format dd/MM/yyyy")]
    public async Task CreateUser_WithInvalidJoinedDate_ShouldReturnFailure(
        string joinedDate,
        string expectedMessage)
    {
        // Arrange
        var request = BuildRequest(joinedDate: joinedDate);

        // Act
        var result = await Sut.CreateUser(request);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains(expectedMessage, result.Error);

        RepoMock.Verify(x => x.InsertAsync(It.IsAny<User>()), Times.Never);
        RepoMock.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task CreateUser_WhenUserUnder18_ShouldReturnFailure()
    {
        // Arrange
        var request = BuildRequest(dob: DateTime.Today.AddYears(-17).ToString("dd/MM/yyyy"));

        // Act
        var result = await Sut.CreateUser(request);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains("User is under 18. Please select a different date", result.Error);

        RepoMock.Verify(x => x.InsertAsync(It.IsAny<User>()), Times.Never);
        RepoMock.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task CreateUser_WhenJoinedDateBefore18YearsOld_ShouldReturnFailure()
    {
        // Arrange
        var request = BuildRequest(dob: "19/05/2002", joinedDate: "18/05/2020");

        // Act
        var result = await Sut.CreateUser(request);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains(
            "User under the age of 18 may not join company. Please select a different date",
            result.Error);

        RepoMock.Verify(x => x.InsertAsync(It.IsAny<User>()), Times.Never);
        RepoMock.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Theory]
    [InlineData("23/05/2026")] // Saturday
    [InlineData("24/05/2026")] // Sunday
    public async Task CreateUser_WhenJoinedDateIsWeekend_ShouldReturnFailure(string joinedDate)
    {
        // Arrange
        var request = BuildRequest(joinedDate: joinedDate);

        // Act
        var result = await Sut.CreateUser(request);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains(
            "Joined date is Saturday or Sunday. Please select a different date",
            result.Error);

        RepoMock.Verify(x => x.InsertAsync(It.IsAny<User>()), Times.Never);
        RepoMock.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task CreateUser_WithInvalidGender_ShouldReturnFailure()
    {
        // Arrange
        var request = BuildRequest(
            gender: (Gender)999
        );

        // Act
        var result = await Sut.CreateUser(request);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains("Invalid Gender", result.Error);

        RepoMock.Verify(x => x.InsertAsync(It.IsAny<User>()), Times.Never);
        RepoMock.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task CreateUser_WithInvalidRole_ShouldReturnFailure()
    {
        // Arrange
        var request = BuildRequest(
            role: (Role)999
        );

        // Act
        var result = await Sut.CreateUser(request);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains("Invalid Role", result.Error);

        RepoMock.Verify(x => x.InsertAsync(It.IsAny<User>()), Times.Never);
        RepoMock.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    private static CreateUserRequest BuildRequest(
        string? firstName = "Duy",
        string? lastName = "Nguyen Van",
        string dob = "19/05/2002",
        string joinedDate = "25/05/2026",
        Gender gender = Gender.Male,
        Role role = Role.Staff)
    {
        return new CreateUserRequest
        {
            FirstName = firstName!,
            LastName = lastName!,
            DateOfBirth = dob,
            JoinedDate = joinedDate,
            Gender = gender,
            Type = role
        };
    }
}