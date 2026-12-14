using System;
using EcobinSellerService.Application.DTOs.Request;
using EcobinSellerService.Application.Interfaces.HandlerInterfaces;
using EcobinSellerService.Application.Interfaces.RepositoryInterfaces;
using EcobinSellerService.Domain.Enums;

namespace EcobinSellerService.Application.Features;

public class GetUsersByIdsHandler : IGetUsersByIdsHandler
{
    private readonly IUserRepository _userRepository;

    public GetUsersByIdsHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<IReadOnlyList<UserSummaryDto>> Handle(
        IReadOnlyCollection<long> userIds,
        CancellationToken cancellationToken)
    {
        var users = await _userRepository.GetByIdsAsync(
            userIds,
            cancellationToken);

        return users
            .Where(user => user.AccountType == AccountType.Seller)
            .Select(user => new UserSummaryDto
            {
                Id = user.Id,
                Name = user.Name,
                Address = user.Address,
                Email = user.Email,
                Phone = user.Phone
            })
            .ToList();
    }
}
