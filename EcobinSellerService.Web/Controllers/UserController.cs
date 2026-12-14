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
    private readonly IGetAllCollectors _getAllCollectors;
    private readonly IGetAllUsersHandler _getAllUsersHandler;

    public UserController(
        IGetUserProfileHandler profileHandler,
        IGetAllCollectors getAllCollectors,
        IGetAllUsersHandler getAllUsersHandler)
    {
        _profileHandler = profileHandler;
        _getAllCollectors = getAllCollectors;
        _getAllUsersHandler = getAllUsersHandler;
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

    [HttpGet("collectors")]
    [Authorize(Roles = "Seller")]
    public async Task<IActionResult> GetAllCollectors(CancellationToken cancellationToken)
    {
        var collectors = await _getAllCollectors.Handle(cancellationToken);

        return Ok(collectors);
    }

    [HttpGet]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> GetAllUsers(CancellationToken cancellationToken)
    {
        var users = await _getAllUsersHandler.Handle(cancellationToken);

        return Ok(users);
    }
}
