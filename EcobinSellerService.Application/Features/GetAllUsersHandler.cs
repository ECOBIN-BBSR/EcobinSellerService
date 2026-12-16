using System;
using EcobinSellerService.Application.DTOs.Request;
using EcobinSellerService.Application.Interfaces.HandlerInterfaces;
using EcobinSellerService.Application.Interfaces.RepositoryInterfaces;

namespace EcobinSellerService.Application.Features;

public class GetAllUsersHandler : IGetAllUsersHandler
{
    private readonly IUserRepository _userRepository;

    public GetAllUsersHandler(
        IUserRepository userRepository
    )
    {
        _userRepository = userRepository;
    }

    public async Task<IReadOnlyList<UsersResponseDto>> Handle(
        CancellationToken cancellationToken = default
    )
    {
        var users = await _userRepository.GetAllUsersAsync(
            cancellationToken);

        return users.Select(u => new UsersResponseDto
        {
            Id = u.Id,
            Name = u.Name,
            Address = u.Address,
            Email = u.Email,
            Phone = u.Phone,
            AccountType = u.AccountType,
            UserStatus = u.UserStatus
        }).ToList();
    }
}
