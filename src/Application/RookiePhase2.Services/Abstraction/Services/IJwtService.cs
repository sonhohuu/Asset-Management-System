using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace RookiePhase2.Services.Abstraction.Services
{
    public interface IJwtService
    {
        string GenerateAccessToken(User user);
        string GenerateRefreshToken();
        ClaimsPrincipal GetPrincipalFromExpiredToken(string token);
    }
}
