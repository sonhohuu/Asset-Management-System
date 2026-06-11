using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RookiePhase2.Contracts.Requests.Authentication;
using RookiePhase2.Contracts.Responses.Authentication;
using RookiePhase2.Services.Abstraction.Services;
using RookiePhase2.Repositories.Interface;
using RookiePhase2.Services.Common.Models;
using Xunit;

namespace RookiePhase2.ControllerTests.Tests.Authentication;

public class AuthenticationControllerTests
{
    private readonly Mock<IAuthenticationService> _authService = new();
    private readonly Mock<ICurrentUserService> _currentUser = new();

    private AuthenticationController CreateController()
    {
        var controller = new AuthenticationController(_authService.Object, _currentUser.Object);
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext()
        };
        return controller;
    }

    [Fact]
    public async Task Login_Success_SetsRefreshTokenCookieAndReturnsOk()
    {
        var controller = CreateController();
        var response = new SignInResponse { RefreshToken = "rtoken", AccessToken = "at" };
        _authService.Setup(s => s.LoginAsync(It.IsAny<SignInRequest>()))
            .ReturnsAsync(TResult<SignInResponse>.Success(response));

        var result = await controller.Login(new SignInRequest());

        result.Should().BeOfType<OkObjectResult>();
        controller.Response.Headers["Set-Cookie"].ToString().Should().Contain("refreshToken");
    }

    [Fact]
    public async Task RefreshToken_MissingCookie_ReturnsUnauthorized()
    {
        var controller = CreateController();

        var result = await controller.RefreshToken();

        result.Should().BeOfType<UnauthorizedObjectResult>();
        var unauthorized = result as UnauthorizedObjectResult;
        unauthorized!.Value.Should().Be("Refresh token is missing.");
    }

    [Fact]
    public async Task RefreshToken_Success_UpdatesCookieAndReturnsOk()
    {
        var controller = CreateController();
        controller.Request.Headers["Cookie"] = "refreshToken=oldtoken";
        var response = new SignInResponse { RefreshToken = "newtoken", AccessToken = "at" };
        _authService.Setup(s => s.RefreshTokenAsync("oldtoken"))
            .ReturnsAsync(TResult<SignInResponse>.Success(response));

        var result = await controller.RefreshToken();

        result.Should().BeOfType<OkObjectResult>();
        controller.Response.Headers["Set-Cookie"].ToString().Should().Contain("refreshToken");
    }

    [Fact]
    public async Task ChangePasswordFirstTime_Success_ReturnsNoContent()
    {
        var controller = CreateController();
        _currentUser.SetupGet(c => c.UserId).Returns(Guid.NewGuid());
        var request = new ChangePasswordFirstTime { NewPassword = "P@ssw0rd" };
        _authService.Setup(s => s.ChangePasswordFirstTimeAsync(It.IsAny<Guid?>(), It.IsAny<ChangePasswordFirstTime>()))
            .ReturnsAsync(TResult.Success());

        var result = await controller.ChangePasswordFirstTime(request);

        result.Should().BeOfType<NoContentResult>();
    }

    [Fact]
    public async Task Logout_Success_DeletesCookieAndReturnsNoContent()
    {
        var controller = CreateController();
        _currentUser.SetupGet(c => c.UserId).Returns(Guid.NewGuid());
        _authService.Setup(s => s.LogoutAsync(It.IsAny<Guid?>())).ReturnsAsync(TResult.Success());

        var result = await controller.Logout();

        result.Should().BeOfType<NoContentResult>();
        controller.Response.Headers["Set-Cookie"].ToString().Should().Contain("refreshToken");
    }

    [Fact]
    public async Task Logout_UnauthorizedFailure_ReturnsUnauthorized()
    {
        var controller = CreateController();
        _currentUser.SetupGet(c => c.UserId).Returns(Guid.NewGuid());
        _authService.Setup(s => s.LogoutAsync(It.IsAny<Guid?>()))
            .ReturnsAsync(TResult.Failure("unauth", Services.Common.Constants.ErrorCodes.UNAUTHORIZED));

        var result = await controller.Logout();

        result.Should().BeOfType<UnauthorizedObjectResult>();
    }
}
