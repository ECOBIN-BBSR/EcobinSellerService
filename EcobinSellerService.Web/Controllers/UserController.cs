using EcobinSellerService.Application.DTOs.Request;
using EcobinSellerService.Application.Interfaces.HandlerInterfaces;
using EcobinSellerService.Domain.Enums;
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
    private readonly IGetUsersByIdsHandler _getUsersByIdsHandler;   
    private readonly IUpdateUserStatusHandler _updateUserStatusHandler;
    public UserController(
        IGetUserProfileHandler profileHandler,
        IGetAllCollectors getAllCollectors,
        IGetAllUsersHandler getAllUsersHandler,
        IGetUsersByIdsHandler getUsersByIdsHandler,
        IUpdateUserStatusHandler updateUserStatusHandler)
    {
        _profileHandler = profileHandler;
        _getAllCollectors = getAllCollectors;
        _getAllUsersHandler = getAllUsersHandler;
        _getUsersByIdsHandler = getUsersByIdsHandler;
        _updateUserStatusHandler = updateUserStatusHandler;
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


    [HttpPost("by-ids")]
    [Authorize(Roles = "Collector,DeliveryBoy,SuperAdmin")]
    public async Task<IActionResult> GetUsersByIds(
        [FromBody] GetUsersByIdsRequest request,
        CancellationToken cancellationToken)
    {
        var userIds = request.UserIds.Distinct().ToList();

        var users = await _getUsersByIdsHandler.Handle(
            userIds,
            cancellationToken);

        return Ok(users);
    }

    [HttpPatch("{userId:long}/status")]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> UpdateUserStatus(
        long userId,
        [FromBody] UpdateUserStatusRequestDto request,
        CancellationToken cancellationToken)
    {
        var modifiedBy = User.FindFirst(ClaimTypes.Email)?.Value;

        if (string.IsNullOrEmpty(modifiedBy))
        {
            return Unauthorized(new
            {
                message = "Unable to identify the requesting user."
            });
        }
        
        request.Id = userId;
        request.ModifiedBy = modifiedBy;

        await _updateUserStatusHandler.Handle(
            request,
            cancellationToken);

        return Ok(new
        {
            message = "User status updated successfully."
        });
    }

    // Internal endpoint for DeliveryService
    [HttpGet("~/api/internal/users/{userId:long}/delivery-details")]
    [Authorize(Roles = "Collector")]
    public async Task<IActionResult> GetCollectorDeliveryDetails(
        long userId,
        CancellationToken cancellationToken)
    {
        var userIdClaim = User.FindFirst("sub")
                          ?? User.FindFirst(ClaimTypes.NameIdentifier);

        if (userIdClaim == null ||
            !long.TryParse(userIdClaim.Value, out var authenticatedUserId))
        {
            return Unauthorized(new
            {
                message = "Invalid user identity."
            });
        }

        // A Collector can only retrieve their own details.
        if (authenticatedUserId != userId)
        {
            return Forbid();
        }

        var profile = await _profileHandler.Handle(
            userId,
            cancellationToken);

        if (profile == null)
        {
            return NotFound(new
            {
                message = "Collector not found."
            });
        }

        if (profile.AccountType != AccountType.Collector)
        {
            return Forbid();
        }

        return Ok(new
        {
            profile.Id,
            profile.Name,
            profile.Address
        });
    }
}
