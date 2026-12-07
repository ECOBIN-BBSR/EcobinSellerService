using EcobinSellerService.Application.DTOs.Request;

namespace EcobinSellerService.Application.Interfaces.HandlerInterfaces
{
    public interface IGetUserProfileHandler
    {
        Task<UserProfileResponseDto?> Handle(
            long userId,
            CancellationToken cancellationToken);
    }
}
