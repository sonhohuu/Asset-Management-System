using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using RookiePhase2.Services.Common.Constants;
using RookiePhase2.Services.Common.Options;
using RookiePhase2.ServiceTests.Abstraction.Helpers;

namespace RookiePhase2.ServiceTests.Tests.Providers;

public class JwtServiceTests
{
    private readonly JwtOptions _jwtOptions;
    private readonly JwtService _jwtService;

    public JwtServiceTests()
    {
        _jwtOptions = new JwtOptions
        {
            SecretKey = "ThisIsAVeryLongSecretKeyForJwtTesting123456789",
            Issuer = "TestIssuer",
            Audience = "TestAudience",
            AccessTokenExpirationMinutes = 30
        };

        var options = Options.Create(_jwtOptions);

        _jwtService = new JwtService(options);
    }

    [Fact]
    public void GenerateAccessToken_ShouldGenerateValidJwtToken()
    {
        // Arrange
        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = "john.doe",
            Role = Role.Admin,
            HasChangedPasswordFirstTime = true,
            Location = Location.HCM
        };

        // Act
        var token = _jwtService.GenerateAccessToken(user);

        // Assert
        token.Should().NotBeNullOrWhiteSpace();

        var handler = new JwtSecurityTokenHandler();
        var jwt = handler.ReadJwtToken(token);

        jwt.Issuer.Should().Be(_jwtOptions.Issuer);
        jwt.Audiences.Should().Contain(_jwtOptions.Audience);

        jwt.Claims.First(c => c.Type == AppClaimTypes.UserId)
            .Value.Should().Be(user.Id.ToString());

        jwt.Claims.First(c => c.Type == AppClaimTypes.UserName)
            .Value.Should().Be(user.Username);

        jwt.Claims.First(c => c.Type == AppClaimTypes.Role)
            .Value.Should().Be(user.Role.ToString());

        jwt.Claims.First(c => c.Type == AppClaimTypes.HasChangedPasswordFirstTime)
            .Value.Should().Be("True");

        jwt.Claims.First(c => c.Type == AppClaimTypes.Location)
            .Value.Should().Be(user.Location.ToString());

        jwt.Claims.Should().Contain(c => c.Type == JwtRegisteredClaimNames.Jti);
    }

    [Fact]
    public void GenerateRefreshToken_ShouldGenerateUniqueToken()
    {
        // Act
        var token1 = _jwtService.GenerateRefreshToken();
        var token2 = _jwtService.GenerateRefreshToken();

        // Assert
        token1.Should().NotBeNullOrWhiteSpace();
        token2.Should().NotBeNullOrWhiteSpace();

        token1.Should().NotBe(token2);
    }

    [Fact]
    public void GetPrincipalFromExpiredToken_ShouldReturnPrincipal_WhenTokenExpired()
    {
        // Arrange
        var token = new JwtServiceHelper().GenerateExpiredToken();

        // Act
        var principal = _jwtService.GetPrincipalFromExpiredToken(token);

        // Assert
        principal.Should().NotBeNull();

        principal.FindFirst(AppClaimTypes.UserName)!
            .Value.Should().Be("john.doe");
    }

    [Fact]
    public void GetPrincipalFromExpiredToken_ShouldThrow_WhenSignatureInvalid()
    {
        // Arrange
        var wrongOptions = Options.Create(new JwtOptions
        {
            SecretKey = "AnotherSecretKey12345678901234567890",
            Issuer = _jwtOptions.Issuer,
            Audience = _jwtOptions.Audience
        });

        var wrongJwtService = new JwtService(wrongOptions);

        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = "john",
            Role = Role.Admin,
            Location = Location.HCM
        };

        var token = wrongJwtService.GenerateAccessToken(user);

        // Act
        Action action = () =>
            _jwtService.GetPrincipalFromExpiredToken(token);

        // Assert
        action.Should().Throw<SecurityTokenInvalidSignatureException>();
    }
    
    [Fact]
    public void GetPrincipalFromExpiredToken_ShouldThrow_WhenAudienceInvalid()
    {
        // Arrange
        var claims = new List<Claim>
        {
            new(AppClaimTypes.UserName, "john")
        };

        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(
                System.Text.Encoding.UTF8.GetBytes(_jwtOptions.SecretKey)),
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _jwtOptions.Issuer,
            audience: "WrongAudience",
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(-1),
            signingCredentials: credentials);

        var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

        // Act
        Action action = () =>
            _jwtService.GetPrincipalFromExpiredToken(tokenString);

        // Assert
        action.Should().Throw<SecurityTokenInvalidAudienceException>();
    }

    [Fact]
    public void GetPrincipalFromExpiredToken_ShouldThrow_WhenIssuerInvalid()
    {
        // Arrange
        var claims = new List<Claim>
        {
            new(AppClaimTypes.UserName, "john")
        };

        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(
                System.Text.Encoding.UTF8.GetBytes(_jwtOptions.SecretKey)),
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: "WrongIssuer",
            audience: _jwtOptions.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(-1),
            signingCredentials: credentials);

        var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

        // Act
        Action action = () =>
            _jwtService.GetPrincipalFromExpiredToken(tokenString);

        // Assert
        action.Should().Throw<SecurityTokenInvalidIssuerException>();
    }

    [Fact]
    public void GetPrincipalFromExpiredToken_ShouldThrow_WhenTokenMalformed()
    {
        // Arrange
        var malformedToken = "abc.def.ghi";

        // Act
        Action action = () =>
            _jwtService.GetPrincipalFromExpiredToken(malformedToken);

        // Assert
        action.Should().Throw<ArgumentException>();
    }
}