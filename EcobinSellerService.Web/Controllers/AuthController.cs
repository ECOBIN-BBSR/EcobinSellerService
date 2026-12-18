
using EcobinSellerService.Application.DTOs.Request;
using EcobinSellerService.Application.Features;
using EcobinSellerService.Application.Interfaces;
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
        try
        {
            var result = await _registerHandler.Handle(
                request,
                AccountType.Seller,
                UserStatus.Pending,
                cancellationToken);

            return Created($"/api/users/{result.Id}", result);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    // Register Collector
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
                UserStatus.Pending,
                cancellationToken);

            return Created($"/api/users/{result.Id}", result);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    // Register Delivery Boy
    [HttpPost("register/delivery-boy")]
    [AllowAnonymous]
    public async Task<IActionResult> RegisterDeliveryBoy(
        [FromBody] RegisterUserRequestDto request,
        CancellationToken cancellationToken)
        {
            try
            {
                var result = await _registerHandler.Handle(
                    request,
                    AccountType.DeliveryBoy,
                    UserStatus.Pending,
                    cancellationToken);

                return Created($"/api/users/{result.Id}", result);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

    [HttpPost("register/super-admin")]
    [AllowAnonymous]

    public async Task<IActionResult> RegisterSuperAdmin(
        [FromBody] RegisterUserRequestDto registerUserRequestDto,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _registerHandler.Handle(
                registerUserRequestDto,
                AccountType.SuperAdmin,
                UserStatus.Accept,
                cancellationToken
            );

            return Created($"/api/users/{result.Id}", result);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new{message = ex.Message});
        }
    }

    // Login for both Sellers and Collectors
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login(
        [FromBody] LoginUserRequestDto request,
        CancellationToken cancellationToken)
    {
        try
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
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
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

            Response.Cookies.Append(
                "refreshToken",
                result.RefreshToken,
                GetRefreshCookieOptions(
                    DateTimeOffset.UtcNow.AddDays(7)));

            return Ok(result.Response);
        }
        catch (UnauthorizedAccessException ex)
        {
            Response.Cookies.Delete(
                "refreshToken",
                GetRefreshCookieOptions(null));

            return Unauthorized(new { message = ex.Message });
        }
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
            SameSite = SameSiteMode.None,
            Expires = expires,
            Path = "/api/auth"
        };
    }
}
