
using EcobinSellerService.Application.DTOs.Request;
using EcobinSellerService.Application.Interfaces.HandlerInterfaces;
using EcobinSellerService.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcobinSellerService.Web.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IRegisterUserHandler _registerHandler;
    private readonly IVerifyRegistrationOtpHandler _verifyRegistrationHandler;
    private readonly ILoginUserHandler _loginHandler;
    private readonly IVerifyLoginOtpHandler _verifyLoginHandler;
    private readonly IRefreshTokenUserHandler _refreshHandler;
    private readonly ILogoutUserHandler _logoutHandler;

    public AuthController(
        IRegisterUserHandler registerHandler,
        IVerifyRegistrationOtpHandler verifyRegistrationHandler,
        ILoginUserHandler loginHandler,
        IVerifyLoginOtpHandler verifyLoginHandler,
        IRefreshTokenUserHandler refreshHandler,
        ILogoutUserHandler logoutHandler)
    {
        _registerHandler = registerHandler;
        _verifyRegistrationHandler = verifyRegistrationHandler;
        _loginHandler = loginHandler;
        _verifyLoginHandler = verifyLoginHandler;
        _refreshHandler = refreshHandler;
        _logoutHandler = logoutHandler;
    }

    // 1. Request Seller Registration OTP
    [HttpPost("register/seller")]
    [AllowAnonymous]
    public async Task<IActionResult> RegisterSeller(
        [FromBody] RegisterUserRequestDto request,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _registerHandler.Handle(
                request,
                AccountType.Seller,
                cancellationToken);

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    // 2. Request Collector Registration OTP
    [HttpPost("register/collector")]
    [AllowAnonymous]
    public async Task<IActionResult> RegisterCollector(
        [FromBody] RegisterUserRequestDto request,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _registerHandler.Handle(
                request,
                AccountType.Collector,
                cancellationToken);

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    // 3. Verify Registration OTP
    [HttpPost("register/verify")]
    [AllowAnonymous]
    public async Task<IActionResult> VerifyRegistration(
        [FromBody] VerifyRegistrationOtpRequestDto request,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _verifyRegistrationHandler.Handle(
                request,
                cancellationToken);

            SetRefreshTokenCookie(result.RefreshToken);

            return Ok(result.Response);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    // 4. Request Login OTP
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login(
        [FromBody] LoginUserOtpRequestDto request,
        CancellationToken cancellationToken)
    {
        var result = await _loginHandler.Handle(
            request,
            cancellationToken);

        return Ok(result);
    }

    // 5. Verify Login OTP
    [HttpPost("login/verify")]
    [AllowAnonymous]
    public async Task<IActionResult> VerifyLogin(
        [FromBody] VerifyLoginOtpRequestDto request,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _verifyLoginHandler.Handle(
                request,
                cancellationToken);

            SetRefreshTokenCookie(result.RefreshToken);

            return Ok(result.Response);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
    }

    // 6. Refresh access token
    [HttpPost("refresh")]
    [AllowAnonymous]
    public async Task<IActionResult> Refresh(
        CancellationToken cancellationToken)
    {
        var refreshToken = Request.Cookies["refreshToken"];

        if (string.IsNullOrEmpty(refreshToken))
        {
            return Unauthorized(new
            {
                message = "Refresh token is missing. Please log in again."
            });
        }

        try
        {
            var result = await _refreshHandler.Handle(
                refreshToken,
                cancellationToken);

            SetRefreshTokenCookie(result.RefreshToken);

            return Ok(result.Response);
        }
        catch (UnauthorizedAccessException ex)
        {
            DeleteRefreshTokenCookie();

            return Unauthorized(new { message = ex.Message });
        }
    }

    // 7. Logout
    [HttpPost("logout")]
    [AllowAnonymous]
    public async Task<IActionResult> Logout(
        CancellationToken cancellationToken)
    {
        var refreshToken = Request.Cookies["refreshToken"];

        if (!string.IsNullOrEmpty(refreshToken))
        {
            await _logoutHandler.Handle(
                refreshToken,
                cancellationToken);
        }

        DeleteRefreshTokenCookie();

        return Ok(new
        {
            message = "Logged out successfully."
        });
    }

    private void SetRefreshTokenCookie(string refreshToken)
    {
        Response.Cookies.Append(
            "refreshToken",
            refreshToken,
            GetRefreshCookieOptions(
                DateTimeOffset.UtcNow.AddDays(7)));
    }

    private void DeleteRefreshTokenCookie()
    {
        Response.Cookies.Delete(
            "refreshToken",
            GetRefreshCookieOptions(null));
    }

    private static CookieOptions GetRefreshCookieOptions(
        DateTimeOffset? expires)
    {
        return new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Lax,
            Expires = expires,
            Path = "/api/auth"
        };
    }
}
