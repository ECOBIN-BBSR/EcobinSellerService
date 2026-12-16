using System;
using EcobinSellerService.Application.DTOs.Request;

namespace EcobinSellerService.Application.Interfaces.HandlerInterfaces;

public interface IUpdateUserStatusHandler
{
    Task Handle(
        UpdateUserStatusRequestDto updateUserStatusRequestDto,
        CancellationToken cancellationToken
    );
}
