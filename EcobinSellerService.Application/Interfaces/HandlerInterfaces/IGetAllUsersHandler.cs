using System;
using EcobinSellerService.Application.DTOs.Request;

namespace EcobinSellerService.Application.Interfaces.HandlerInterfaces;

public interface IGetAllUsersHandler
{
    Task<IReadOnlyList<UsersResponseDto>> Handle(
        CancellationToken cancellationToken = default);
}
