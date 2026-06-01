using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using RookiePhase2.Services.Common.Constants;
using RookiePhase2.Services.Common.Options;

namespace RookiePhase2.ServiceTests.Abstraction.Helpers;

public class JwtServiceHelper
{
    private readonly JwtOptions _jwtOptions;
    private readonly JwtService _jwtService;

    public JwtServiceHelper()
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

    public string GenerateExpiredToken()
    {
        var claims = new List<Claim>
        {
            new(AppClaimTypes.UserId, Guid.NewGuid().ToString()),
            new(AppClaimTypes.UserName, "john.doe")
        };

        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(
                System.Text.Encoding.UTF8.GetBytes(_jwtOptions.SecretKey)),
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _jwtOptions.Issuer,
            audience: _jwtOptions.Audience,
            claims: claims,
            notBefore: DateTime.UtcNow.AddMinutes(-10),
            expires: DateTime.UtcNow.AddMinutes(-1),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
}
}