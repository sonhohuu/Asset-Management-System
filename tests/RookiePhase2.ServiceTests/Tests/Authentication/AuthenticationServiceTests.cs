using Microsoft.Extensions.Configuration;
using RookiePhase2.Contracts.Requests.Authentication;
using RookiePhase2.Contracts.Responses.Authentication;
using RookiePhase2.Contracts.Responses.Validators;
using RookiePhase2.Domain.Abstraction;
using RookiePhase2.Domain.Entities;
using RookiePhase2.Domain.Enums;
using RookiePhase2.Services.Abstraction.Providers;
using RookiePhase2.Services.Common.Constants;
using RookiePhase2.Services.Common.Models;
using RookiePhase2.Services.Services;

namespace RookiePhase2.ServiceTests.Tests.Authentication;

public class AuthenticationServiceTests
{
    private readonly Mock<IUserRepository> _userRepository = new();
    private readonly Mock<IPasswordHasher> _passwordHasher = new();
    private readonly Mock<IValidatorService> _validatorService = new();
    private readonly Mock<IJwtService> _jwtService = new();
    private readonly Mock<IRefreshTokenRepository> _refreshTokenRepository = new();
    private readonly Mock<IConfiguration> _configuration = new();
    private readonly Mock<IRefreshTokenProvider> _refreshTokenProvider = new();
    private readonly AuthenticationService _sut;

    public AuthenticationServiceTests()
    {
        _configuration
            .Setup(x => x["JwtSettings:RefreshTokenExpirationDays"])
            .Returns("7");

        _refreshTokenProvider
            .Setup(x => x.Generate())
            .Returns("refresh-token");

        _sut = new AuthenticationService(
            _userRepository.Object,
            _passwordHasher.Object,
            _validatorService.Object,
            _jwtService.Object,
            _refreshTokenRepository.Object,
            _configuration.Object,
            _refreshTokenProvider.Object);
    }

    private static User ActiveUser() => new()
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000001"),
        StaffCode = "SD0001",
        FirstName = "Admin",
        LastName = "User",
        Username = "adminuser",
        PasswordHashed = "hashed-password",
        DateOfBirth = new DateTime(1990, 1, 1),
        JoinedDate = DateTime.UtcNow.AddYears(-2),
        Role = Role.Admin,
        Location = Location.HCM,
        HasChangedPasswordFirstTime = true,
        RefreshTokens = new List<RefreshToken>()
    };

    private static User DisabledUser() => new()
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000002"),
        StaffCode = "SD0002",
        FirstName = "Disabled",
        LastName = "User",
        Username = "disableduser",
        PasswordHashed = "hashed-password",
        DateOfBirth = new DateTime(1990, 1, 1),
        JoinedDate = DateTime.UtcNow.AddYears(-2),
        Role = Role.Staff,
        Location = Location.HN,
        HasChangedPasswordFirstTime = true,
        DeletedAtUtc = DateTime.UtcNow,
        RefreshTokens = new List<RefreshToken>()
    };

    [Fact]
    public async Task LoginAsync_ShouldReturnValidationFailure_WhenRequestInvalid()
    {
        var request = new SignInRequest { Username = "user", Password = "password" };

        _validatorService
            .Setup(x => x.ValidateAsync<SignInRequest>(request))
            .ReturnsAsync(new ValidatorResponse
            {
                IsSuccess = false,
                Errors = new Dictionary<string, List<string>>
                {
                    { "Username", new List<string> { "Username is required" } }
                }
            });

        var result = await _sut.LoginAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Validation failed");
        result.ValidationErrors.Should().ContainKey("Username");

        _userRepository.Verify(x => x.GetUserByUsernameAsync(It.IsAny<string>()), Times.Never);
        _passwordHasher.Verify(x => x.Verify(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task LoginAsync_ShouldReturnFailure_WhenUserDoesNotExist()
    {
        var request = new SignInRequest { Username = "unknown", Password = "secret" };

        _validatorService
            .Setup(x => x.ValidateAsync<SignInRequest>(request))
            .ReturnsAsync(new ValidatorResponse { IsSuccess = true });

        _userRepository
            .Setup(x => x.GetUserByUsernameAsync(request.Username))
            .ReturnsAsync((User?)null);

        var result = await _sut.LoginAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be(ErrorCodes.BAD_REQUEST);
        result.Error.Should().Be("Username or password is incorrect. Please try again.");

        _passwordHasher.Verify(x => x.Verify(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task LoginAsync_ShouldReturnFailure_WhenUserIsDisabled()
    {
        var request = new SignInRequest { Username = "disableduser", Password = "secret" };
        var user = DisabledUser();

        _validatorService
            .Setup(x => x.ValidateAsync<SignInRequest>(request))
            .ReturnsAsync(new ValidatorResponse { IsSuccess = true });

        _userRepository
            .Setup(x => x.GetUserByUsernameAsync(request.Username))
            .ReturnsAsync(user);

        var result = await _sut.LoginAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be(ErrorCodes.FORBIDDEN);
        result.Error.Should().Be("Your account is disabled. Please contact with IT Team.");
    }

    [Fact]
    public async Task LoginAsync_ShouldReturnFailure_WhenPasswordIsIncorrect()
    {
        var request = new SignInRequest { Username = "adminuser", Password = "wrong" };
        var user = ActiveUser();

        _validatorService
            .Setup(x => x.ValidateAsync<SignInRequest>(request))
            .ReturnsAsync(new ValidatorResponse { IsSuccess = true });

        _userRepository
            .Setup(x => x.GetUserByUsernameAsync(request.Username))
            .ReturnsAsync(user);

        _passwordHasher
            .Setup(x => x.Verify(request.Password, user.PasswordHashed))
            .Returns(false);

        var result = await _sut.LoginAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be(ErrorCodes.BAD_REQUEST);
        result.Error.Should().Be("Username or password is incorrect. Please try again.");
    }

    [Fact]
    public async Task LoginAsync_ShouldReturnSuccess_WhenCredentialsAreValid()
    {
        var request = new SignInRequest { Username = "adminuser", Password = "secret" };
        var user = ActiveUser();

        _validatorService
            .Setup(x => x.ValidateAsync<SignInRequest>(request))
            .ReturnsAsync(new ValidatorResponse { IsSuccess = true });

        _userRepository
            .Setup(x => x.GetUserByUsernameAsync(request.Username))
            .ReturnsAsync(user);

        _passwordHasher
            .Setup(x => x.Verify(request.Password, user.PasswordHashed))
            .Returns(true);

        _jwtService
            .Setup(x => x.GenerateAccessToken(user))
            .Returns("access-token");

        _refreshTokenRepository
            .Setup(x => x.InsertAsync(It.IsAny<RefreshToken>()))
            .Returns(Task.CompletedTask);

        _refreshTokenRepository
            .Setup(x => x.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        var result = await _sut.LoginAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Data.AccessToken.Should().Be("access-token");
        result.Data.RefreshToken.Should().Be("refresh-token");
        result.Data.Username.Should().Be(user.Username);
        result.Data.Role.Should().Be((int)user.Role);
        result.Data.Location.Should().Be((int)user.Location);
        result.Data.HasChangedPasswordFirstTime.Should().Be(user.HasChangedPasswordFirstTime);

        _refreshTokenRepository.Verify(x => x.InsertAsync(It.Is<RefreshToken>(token =>
            token.UserId == user.Id && token.TokenHashed == "refresh-token")), Times.Once);
        _refreshTokenRepository.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task RefreshTokenAsync_ShouldReturnFailure_WhenTokenNotFound()
    {
        _refreshTokenRepository
            .Setup(x => x.GetRefreshTokenByTokenAndUser("invalid-token"))
            .ReturnsAsync((RefreshToken?)null);

        var result = await _sut.RefreshTokenAsync("invalid-token");

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be(ErrorCodes.UNAUTHORIZED);
        result.Error.Should().Be("Token not found!");
    }

    [Fact]
    public async Task RefreshTokenAsync_ShouldReturnFailure_WhenTokenExpired()
    {
        var refreshToken = new RefreshToken
        {
            Id = Guid.Parse("00000000-0000-0000-0000-000000000010"),
            UserId = Guid.Parse("00000000-0000-0000-0000-000000000001"),
            ExpiresAt = DateTime.UtcNow.AddMinutes(-1),
            User = ActiveUser()
        };

        _refreshTokenRepository
            .Setup(x => x.GetRefreshTokenByTokenAndUser("expired-token"))
            .ReturnsAsync(refreshToken);

        _refreshTokenRepository
            .Setup(x => x.UpdateAsync(refreshToken))
            .Returns(Task.CompletedTask);

        var result = await _sut.RefreshTokenAsync("expired-token");

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be(ErrorCodes.UNAUTHORIZED);
        result.Error.Should().Be("Unauthorized!");
        refreshToken.RevokedAt.Should().NotBeNull();
        refreshToken.RevokedAt.Should().Be(refreshToken.ExpiresAt);

        _refreshTokenRepository.Verify(x => x.UpdateAsync(refreshToken), Times.Once);
    }

    [Fact]
    public async Task RefreshTokenAsync_ShouldReturnSuccess_WhenTokenIsValid()
    {
        var refreshToken = new RefreshToken
        {
            Id = Guid.Parse("00000000-0000-0000-0000-000000000010"),
            UserId = Guid.Parse("00000000-0000-0000-0000-000000000001"),
            ExpiresAt = DateTime.UtcNow.AddMinutes(10),
            User = ActiveUser()
        };

        _refreshTokenRepository
            .Setup(x => x.GetRefreshTokenByTokenAndUser("valid-token"))
            .ReturnsAsync(refreshToken);

        _refreshTokenRepository
            .Setup(x => x.UpdateAsync(It.IsAny<RefreshToken>()))
            .Returns(Task.CompletedTask);
        _refreshTokenRepository
            .Setup(x => x.InsertAsync(It.IsAny<RefreshToken>()))
            .Returns(Task.CompletedTask);
        _refreshTokenRepository
            .Setup(x => x.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        _jwtService
            .Setup(x => x.GenerateAccessToken(refreshToken.User))
            .Returns("new-access-token");

        var result = await _sut.RefreshTokenAsync("valid-token");

        result.IsSuccess.Should().BeTrue();
        result.Data.AccessToken.Should().Be("new-access-token");
        result.Data.RefreshToken.Should().Be("refresh-token");
        result.Data.Username.Should().Be(refreshToken.User.Username);
        result.Data.Role.Should().Be((int)refreshToken.User.Role);
        result.Data.Location.Should().Be((int)refreshToken.User.Location);

        _refreshTokenRepository.Verify(x => x.UpdateAsync(It.Is<RefreshToken>(token => token.RevokedAt.HasValue)), Times.Once);
        _refreshTokenRepository.Verify(x => x.InsertAsync(It.Is<RefreshToken>(token => token.ReplaceByTokenId == refreshToken.Id && token.TokenHashed == "refresh-token")), Times.Once);
        _refreshTokenRepository.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task ChangePasswordAsync_ShouldReturnUnauthorized_WhenUserIdIsNull()
    {
        var result = await _sut.ChangePasswordAsync(null, new ChangePassword { OldPassword = "old", NewPassword = "new" });

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be(ErrorCodes.UNAUTHORIZED);
        result.Error.Should().Be("Unauthorized!");
    }

    [Fact]
    public async Task ChangePasswordAsync_ShouldReturnUnauthorized_WhenUserDoesNotExist()
    {
        _userRepository
            .Setup(x => x.GetUserByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync((User?)null);

        var result = await _sut.ChangePasswordAsync(Guid.NewGuid(), new ChangePassword { OldPassword = "old", NewPassword = "new" });

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be(ErrorCodes.UNAUTHORIZED);
        result.Error.Should().Be("User not exists.");
    }

    [Fact]
    public async Task ChangePasswordAsync_ShouldReturnBadRequest_WhenUserHasNotChangedPasswordFirstTime()
    {
        var user = ActiveUser();
        user.HasChangedPasswordFirstTime = false;

        _userRepository
            .Setup(x => x.GetUserByIdAsync(user.Id))
            .ReturnsAsync(user);

        var result = await _sut.ChangePasswordAsync(user.Id, new ChangePassword { OldPassword = "old", NewPassword = "new" });

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be(ErrorCodes.BAD_REQUEST);
        result.Error.Should().Be("User needs to change password for first time logging in.");
    }

    [Fact]
    public async Task ChangePasswordAsync_ShouldReturnValidationFailure_WhenRequestInvalid()
    {
        var user = ActiveUser();

        _userRepository
            .Setup(x => x.GetUserByIdAsync(user.Id))
            .ReturnsAsync(user);

        _validatorService
            .Setup(x => x.ValidateAsync<ChangePassword>(It.IsAny<ChangePassword>()))
            .ReturnsAsync(new ValidatorResponse
            {
                IsSuccess = false,
                Errors = new Dictionary<string, List<string>>
                {
                    { "NewPassword", new List<string> { "Password is required" } }
                }
            });

        var result = await _sut.ChangePasswordAsync(user.Id, new ChangePassword { OldPassword = "old", NewPassword = "new" });

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Validation failed");
        result.ValidationErrors.Should().ContainKey("NewPassword");

        _passwordHasher.Verify(x => x.Verify(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task ChangePasswordAsync_ShouldReturnFailure_WhenOldPasswordDoesNotMatch()
    {
        var user = ActiveUser();

        _userRepository
            .Setup(x => x.GetUserByIdAsync(user.Id))
            .ReturnsAsync(user);

        _validatorService
            .Setup(x => x.ValidateAsync<ChangePassword>(It.IsAny<ChangePassword>()))
            .ReturnsAsync(new ValidatorResponse { IsSuccess = true });

        _passwordHasher
            .Setup(x => x.Verify("old", user.PasswordHashed))
            .Returns(false);

        var result = await _sut.ChangePasswordAsync(user.Id, new ChangePassword { OldPassword = "old", NewPassword = "new" });

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be(ErrorCodes.BAD_REQUEST);
        result.Error.Should().Be("Wrong password!");
    }

    [Fact]
    public async Task ChangePasswordAsync_ShouldReturnSuccess_WhenPasswordChanged()
    {
        var user = ActiveUser();

        _userRepository
            .Setup(x => x.GetUserByIdAsync(user.Id))
            .ReturnsAsync(user);

        _validatorService
            .Setup(x => x.ValidateAsync<ChangePassword>(It.IsAny<ChangePassword>()))
            .ReturnsAsync(new ValidatorResponse { IsSuccess = true });

        _passwordHasher
            .Setup(x => x.Verify("old", user.PasswordHashed))
            .Returns(true);
        _passwordHasher
            .Setup(x => x.Hash("new"))
            .Returns("new-hashed-password");

        _userRepository
            .Setup(x => x.UpdateAsync(It.IsAny<User>()))
            .Returns(Task.CompletedTask);
        _userRepository
            .Setup(x => x.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        var result = await _sut.ChangePasswordAsync(user.Id, new ChangePassword { OldPassword = "old", NewPassword = "new" });

        result.IsSuccess.Should().BeTrue();
        user.PasswordHashed.Should().Be("new-hashed-password");

        _userRepository.Verify(x => x.UpdateAsync(It.Is<User>(u => u.PasswordHashed == "new-hashed-password")), Times.Once);
        _userRepository.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task ChangePasswordFirstTimeAsync_ShouldReturnUnauthorized_WhenUserIdIsNull()
    {
        var result = await _sut.ChangePasswordFirstTimeAsync(null, new ChangePasswordFirstTime { NewPassword = "new" });

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be(ErrorCodes.UNAUTHORIZED);
        result.Error.Should().Be("Unauthorized!");
    }

    [Fact]
    public async Task ChangePasswordFirstTimeAsync_ShouldThrowNullReference_WhenUserDoesNotExist()
    {
        _userRepository
            .Setup(x => x.GetUserByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync((User?)null);

        await FluentActions.Invoking(() => _sut.ChangePasswordFirstTimeAsync(Guid.NewGuid(), new ChangePasswordFirstTime { NewPassword = "new" }))
            .Should().ThrowAsync<NullReferenceException>();
    }

    [Fact]
    public async Task ChangePasswordFirstTimeAsync_ShouldReturnFailure_WhenAlreadyChangedPassword()
    {
        var user = ActiveUser();

        _userRepository
            .Setup(x => x.GetUserByIdAsync(user.Id))
            .ReturnsAsync(user);

        var result = await _sut.ChangePasswordFirstTimeAsync(user.Id, new ChangePasswordFirstTime { NewPassword = "new" });

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be(ErrorCodes.BAD_REQUEST);
        result.Error.Should().Be("User has already changed password!");
    }

    [Fact]
    public async Task ChangePasswordFirstTimeAsync_ShouldReturnValidationFailure_WhenRequestInvalid()
    {
        var user = ActiveUser();
        user.HasChangedPasswordFirstTime = false;

        _userRepository
            .Setup(x => x.GetUserByIdAsync(user.Id))
            .ReturnsAsync(user);

        _validatorService
            .Setup(x => x.ValidateAsync<ChangePasswordFirstTime>(It.IsAny<ChangePasswordFirstTime>()))
            .ReturnsAsync(new ValidatorResponse
            {
                IsSuccess = false,
                Errors = new Dictionary<string, List<string>>
                {
                    { "NewPassword", new List<string> { "Password is required" } }
                }
            });

        var result = await _sut.ChangePasswordFirstTimeAsync(user.Id, new ChangePasswordFirstTime { NewPassword = "new" });

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Validation failed");
        result.ValidationErrors.Should().ContainKey("NewPassword");
    }

    [Fact]
    public async Task ChangePasswordFirstTimeAsync_ShouldReturnSuccess_WhenPasswordChangedFirstTime()
    {
        var user = ActiveUser();
        user.HasChangedPasswordFirstTime = false;

        _userRepository
            .Setup(x => x.GetUserByIdAsync(user.Id))
            .ReturnsAsync(user);

        _validatorService
            .Setup(x => x.ValidateAsync<ChangePasswordFirstTime>(It.IsAny<ChangePasswordFirstTime>()))
            .ReturnsAsync(new ValidatorResponse { IsSuccess = true });

        _passwordHasher
            .Setup(x => x.Hash("new"))
            .Returns("new-hashed-password");

        _userRepository
            .Setup(x => x.UpdateAsync(It.IsAny<User>()))
            .Returns(Task.CompletedTask);
        _userRepository
            .Setup(x => x.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        var result = await _sut.ChangePasswordFirstTimeAsync(user.Id, new ChangePasswordFirstTime { NewPassword = "new" });

        result.IsSuccess.Should().BeTrue();
        user.PasswordHashed.Should().Be("new-hashed-password");
        user.HasChangedPasswordFirstTime.Should().BeTrue();

        _userRepository.Verify(x => x.UpdateAsync(It.Is<User>(u => u.PasswordHashed == "new-hashed-password" && u.HasChangedPasswordFirstTime)), Times.Once);
        _userRepository.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task LogoutAsync_ShouldReturnUnauthorized_WhenUserIdIsNull()
    {
        var result = await _sut.LogoutAsync(null);

        result.IsSuccess.Should().BeFalse();
        result.ErrorCode.Should().Be(ErrorCodes.UNAUTHORIZED);
        result.Error.Should().Be("You do not have permission!");
    }

    [Fact]
    public async Task LogoutAsync_ShouldRevokeRefreshTokensAndReturnSuccess()
    {
        var tokens = new List<RefreshToken>
        {
            new() { Id = Guid.NewGuid(), UserId = Guid.Parse("00000000-0000-0000-0000-000000000001"), RevokedAt = null },
            new() { Id = Guid.NewGuid(), UserId = Guid.Parse("00000000-0000-0000-0000-000000000001"), RevokedAt = null }
        };

        _refreshTokenRepository
            .Setup(x => x.GetRefreshTokensByUserAndNotRevoked(tokens[0].UserId))
            .ReturnsAsync(tokens);

        var result = await _sut.LogoutAsync(tokens[0].UserId);

        result.IsSuccess.Should().BeTrue();
        tokens.Should().OnlyContain(token => token.RevokedAt.HasValue);
    }
}
