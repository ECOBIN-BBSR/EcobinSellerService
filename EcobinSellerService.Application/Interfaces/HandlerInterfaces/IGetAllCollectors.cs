using System;
using EcobinSellerService.Application.DTOs.Request;

namespace EcobinSellerService.Application.Interfaces.HandlerInterfaces;

public interface IGetAllCollectors
{
    Task<IReadOnlyList<CollectorResponseDto>> Handle(
        CancellationToken cancellationToken = default);
}
