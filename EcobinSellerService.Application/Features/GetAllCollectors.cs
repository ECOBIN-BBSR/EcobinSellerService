using System;
using EcobinSellerService.Application.DTOs.Request;
using EcobinSellerService.Application.Interfaces.HandlerInterfaces;
using EcobinSellerService.Application.Interfaces.RepositoryInterfaces;

namespace EcobinSellerService.Application.Features;

public class GetAllCollectors : IGetAllCollectors
{
    private readonly IUserRepository _userRepository;
    public GetAllCollectors(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<IReadOnlyList<CollectorResponseDto>> Handle(
        CancellationToken cancellationToken = default
    )
    {
        var collectors = await _userRepository.GetAllCollectorsAsync(
            cancellationToken);

        return collectors.Select(c => new CollectorResponseDto
        {
            Id = c.Id,
            Name = c.Name,
            Address = c.Address,
            Email = c.Email,
            Phone = c.Phone
        }).ToList();
    }
}
