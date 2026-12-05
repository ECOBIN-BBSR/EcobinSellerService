
using EcobinSellerService.Application.Features;
using EcobinSellerService.Application.Interfaces.HandlerInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EcobinSellerService.Web.Controllers;

[ApiController]
[Route("api/users")]
[Authorize]
public class UserController : ControllerBase
{
    private readonly IGetUserProfileHandler _profileHandler;

    public UserController(IGetUserProfileHandler profileHandler)
    {
        _profileHandler = profileHandler;
    }

    [HttpGet("me")]
    public async Task<IActionResult> GetMyProfile(
        CancellationToken cancellationToken)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)
                          ?? User.FindFirst("sub");

        if (userIdClaim == null ||
            !long.TryParse(userIdClaim.Value, out var userId))
        {
            return Unauthorized(new
            {
                message = "Invalid user identity."
            });
        }

        var profile = await _profileHandler.Handle(
            userId,
            cancellationToken);

        if (profile == null)
        {
            return NotFound(new
            {
                message = "User profile not found."
            });
        }

        return Ok(profile);
    }
}
