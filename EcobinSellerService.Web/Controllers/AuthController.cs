
using EcobinSellerService.Application.DTOs.Request;
using EcobinSellerService.Application.Exceptions;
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
    private readonly ILoginUserHandler _loginHandler;
    private readonly IRefreshTokenUserHandler _refreshHandler;
    private readonly ILogoutUserHandler _logoutHandler;

    public AuthController(
        IRegisterUserHandler registerHandler,
        ILoginUserHandler loginHandler,
        IRefreshTokenUserHandler refreshHandler,
        ILogoutUserHandler logoutHandler)
    {
        _registerHandler = registerHandler;
        _loginHandler = loginHandler;
        _refreshHandler = refreshHandler;
        _logoutHandler = logoutHandler;
    }

    // Register Seller
    [HttpPost("register/seller")]
    [AllowAnonymous]
    public async Task<IActionResult> RegisterSeller(
        [FromBody] RegisterUserRequestDto request,
        CancellationToken cancellationToken)
    {
        var result = await _registerHandler.Handle(
            request,
            AccountType.Seller,
            cancellationToken);

        return Created($"/api/users/{result.Id}", result);
    }

    // Register Collector
    [HttpPost("register/collector")]
    [AllowAnonymous]
    public async Task<IActionResult> RegisterCollector(
        [FromBody] RegisterUserRequestDto request,
        CancellationToken cancellationToken)
    {
        var result = await _registerHandler.Handle(
            request,
            AccountType.Collector,
            cancellationToken);

        return Created($"/api/users/{result.Id}", result);
    }

    // Login for both Sellers and Collectors
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login(
        [FromBody] LoginUserRequestDto request,
        CancellationToken cancellationToken)
    {
        var result = await _loginHandler.Handle(
            request,
            cancellationToken);

        Response.Cookies.Append(
            "refreshToken",
            result.RefreshToken,
            GetRefreshCookieOptions(
                DateTimeOffset.UtcNow.AddDays(7)));

        return Ok(result.Response);
    }

    // Refresh access token using refresh token cookie
    [HttpPost("refresh")]
    [AllowAnonymous]
    public async Task<IActionResult> Refresh(
        CancellationToken cancellationToken)
    {
        var refreshToken = Request.Cookies["refreshToken"];

        if (string.IsNullOrEmpty(refreshToken))
        {
            throw new InvalidRefreshTokenException(
                "Refresh token is missing. Please log in again.");
        }

        var result = await _refreshHandler.Handle(
            refreshToken,
            cancellationToken);

        Response.Cookies.Append(
            "refreshToken",
            result.RefreshToken,
            GetRefreshCookieOptions(
                DateTimeOffset.UtcNow.AddDays(7)));

        return Ok(result.Response);
    }

    // Logout and revoke refresh token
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

        Response.Cookies.Delete(
            "refreshToken",
            GetRefreshCookieOptions(null));

        return Ok(new
        {
            message = "Logged out successfully."
        });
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
