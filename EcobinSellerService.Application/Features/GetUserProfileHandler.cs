
using EcobinSellerService.Application.DTOs.Request;
using EcobinSellerService.Application.Exceptions;
using EcobinSellerService.Application.Interfaces.HandlerInterfaces;
using EcobinSellerService.Application.Interfaces.RepositoryInterfaces;

namespace EcobinSellerService.Application.Features;

public class GetUserProfileHandler : IGetUserProfileHandler
{
    private readonly IUserRepository _userRepository;

    public GetUserProfileHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<UserProfileResponseDto> Handle(
        long userId,
        CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(
            userId,
            cancellationToken);

        if (user == null)
            throw new NotFoundException("User profile not found.");

        return new UserProfileResponseDto
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            Phone = user.Phone,
            Address = user.Address,
            AccountType = user.AccountType
        };
    }
}
