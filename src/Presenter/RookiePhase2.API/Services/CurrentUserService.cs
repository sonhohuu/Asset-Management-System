using RookiePhase2.Repositories.Interface;
using RookiePhase2.Services.Common.Constants;
using System.Security.Claims;

namespace RookiePhase2.API.Service;

public class CurrentUserService : ICurrentUserService
{
    public CurrentUserService(IHttpContextAccessor? httpContextAccessor)
    {
        UserName = string.Empty;

        var httpContext = httpContextAccessor?.HttpContext;
        if (httpContext?.User != null &&
            httpContext.User.Identity != null &&
            httpContext.User.Identity!.IsAuthenticated)
            FillCurrentUserInfoData(httpContext.User);

        Role ??= string.Empty;
    }

    public Guid? UserId { get; set; }
    public string UserName { get; set; }
    public bool IsAuthenticated { get; set; }
    public string Role { get; set; }
    public bool IsFirstLogin { get; set; }
    public string Location { get; set; }

    private void FillCurrentUserInfoData(ClaimsPrincipal claimsPrincipal)
    {
        if (Guid.TryParse(claimsPrincipal.FindFirstValue(AppClaimTypes.UserId), out var userId)) UserId = userId;

        UserName = claimsPrincipal.FindFirstValue(AppClaimTypes.UserName)!;

        Role = claimsPrincipal.FindFirstValue(AppClaimTypes.Role)!;

        Location = claimsPrincipal.FindFirstValue(AppClaimTypes.Location)!;


        IsAuthenticated = true;
    }
}
