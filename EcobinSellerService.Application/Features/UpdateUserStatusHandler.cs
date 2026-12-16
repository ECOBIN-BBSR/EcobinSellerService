using System;
using EcobinSellerService.Application.DTOs.Request;
using EcobinSellerService.Application.Interfaces.HandlerInterfaces;
using EcobinSellerService.Application.Interfaces.RepositoryInterfaces;
using EcobinSellerService.Domain.Enums;

namespace EcobinSellerService.Application.Features;

public class UpdateUserStatusHandler : IUpdateUserStatusHandler
{
    private readonly IUserRepository _userRepository;

    public UpdateUserStatusHandler(
        IUserRepository userRepository
    )
    {
        _userRepository = userRepository;
    }

    public async Task Handle(
        UpdateUserStatusRequestDto request,
        CancellationToken cancellationToken)
    {
        if (!Enum.IsDefined(typeof(UserStatus), request.UserStatus))
        {
            throw new ArgumentException("Invalid user status.");
        }

        var user = await _userRepository.GetByIdAsync(
            request.Id,
            cancellationToken);

        if (user == null)
        {
            throw new KeyNotFoundException("User not found.");
        }

        user.UserStatus = request.UserStatus;

        user.ModifiedAt = DateTime.UtcNow;
        user.ModifiedBy = request.ModifiedBy;

        await _userRepository.UpdateAsync(
            user,
            cancellationToken);
    }
}
