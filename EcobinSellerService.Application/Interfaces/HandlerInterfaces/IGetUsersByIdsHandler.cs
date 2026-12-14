using System;
using EcobinSellerService.Application.DTOs.Request;

namespace EcobinSellerService.Application.Interfaces.HandlerInterfaces;

public interface IGetUsersByIdsHandler
{
    Task<IReadOnlyList<UserSummaryDto>> Handle(
        IReadOnlyCollection<long> userIds,
        CancellationToken cancellationToken);
}
