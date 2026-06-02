using RookiePhase2.Contracts.Requests.Authentication;
using RookiePhase2.Services.Validators.Authentication;

namespace RookiePhase2.ServiceTests.Tests.Authentication;

public class AuthenticationValidatorTests
{
    public static IEnumerable<object[]> InvalidSignInRequests()
    {
        yield return new object[]
        {
            new SignInRequest { Username = string.Empty, Password = "password" },
            "Username"
        };

        yield return new object[]
        {
            new SignInRequest { Username = "user", Password = string.Empty },
            "Password"
        };

        yield return new object[]
        {
            new SignInRequest { Username = "user", Password = "short" },
            "Password"
        };
    }

    [Theory]
    [MemberData(nameof(InvalidSignInRequests))]
    public void SignInRequestValidator_ShouldBeInvalid_WhenRequestIsInvalid(SignInRequest request, string expectedProperty)
    {
        var validator = new SignInRequestValidator();

        var result = validator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Select(x => x.PropertyName).Should().Contain(expectedProperty);
    }

    [Fact]
    public void SignInRequestValidator_ShouldBeValid_WhenRequestIsValid()
    {
        var validator = new SignInRequestValidator();
        var request = new SignInRequest
        {
            Username = "validuser",
            Password = "StrongP@ss1"
        };

        var result = validator.Validate(request);

        result.IsValid.Should().BeTrue();
    }

    public static IEnumerable<object[]> InvalidChangePasswordRequests()
    {
        yield return new object[]
        {
            new ChangePassword { OldPassword = string.Empty, NewPassword = "ValidP@ss1" },
            "OldPassword"
        };

        yield return new object[]
        {
            new ChangePassword { OldPassword = "short", NewPassword = "ValidP@ss1" },
            "OldPassword"
        };

        yield return new object[]
        {
            new ChangePassword { OldPassword = "ValidP@ss1", NewPassword = string.Empty },
            "NewPassword"
        };

        yield return new object[]
        {
            new ChangePassword { OldPassword = "ValidP@ss1", NewPassword = "short" },
            "NewPassword"
        };

        yield return new object[]
        {
            new ChangePassword { OldPassword = "ValidP@ss1", NewPassword = "validpass1" },
            "NewPassword"
        };

        yield return new object[]
        {
            new ChangePassword { OldPassword = "ValidP@ss1", NewPassword = "VALIDPASS1" },
            "NewPassword"
        };
    }

    [Theory]
    [MemberData(nameof(InvalidChangePasswordRequests))]
    public void ChangePasswordValidator_ShouldBeInvalid_WhenRequestIsInvalid(ChangePassword request, string expectedProperty)
    {
        var validator = new ChangePasswordValidator();

        var result = validator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Select(x => x.PropertyName).Should().Contain(expectedProperty);
    }

    [Fact]
    public void ChangePasswordValidator_ShouldBeValid_WhenRequestIsValid()
    {
        var validator = new ChangePasswordValidator();
        var request = new ChangePassword
        {
            OldPassword = "OldP@ssword1",
            NewPassword = "NewP@ssword1"
        };

        var result = validator.Validate(request);

        result.IsValid.Should().BeTrue();
    }

    public static IEnumerable<object[]> InvalidChangePasswordFirstTimeRequests()
    {
        yield return new object[]
        {
            new ChangePasswordFirstTime { NewPassword = string.Empty },
            "NewPassword"
        };

        yield return new object[]
        {
            new ChangePasswordFirstTime { NewPassword = "short" },
            "NewPassword"
        };

        yield return new object[]
        {
            new ChangePasswordFirstTime { NewPassword = "validpass1" },
            "NewPassword"
        };

        yield return new object[]
        {
            new ChangePasswordFirstTime { NewPassword = "VALIDPASS1" },
            "NewPassword"
        };
    }

    [Theory]
    [MemberData(nameof(InvalidChangePasswordFirstTimeRequests))]
    public void ChangePasswordFirstTimeValidator_ShouldBeInvalid_WhenRequestIsInvalid(ChangePasswordFirstTime request, string expectedProperty)
    {
        var validator = new ChangePasswordFirstTimeValidator();

        var result = validator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Select(x => x.PropertyName).Should().Contain(expectedProperty);
    }

    [Fact]
    public void ChangePasswordFirstTimeValidator_ShouldBeValid_WhenRequestIsValid()
    {
        var validator = new ChangePasswordFirstTimeValidator();
        var request = new ChangePasswordFirstTime
        {
            NewPassword = "NewP@ssword1"
        };

        var result = validator.Validate(request);

        result.IsValid.Should().BeTrue();
    }
}
