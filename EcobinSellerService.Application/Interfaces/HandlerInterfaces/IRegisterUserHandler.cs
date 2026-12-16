using EcobinSellerService.Application.DTOs.Request;
using EcobinSellerService.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace EcobinSellerService.Application.Interfaces.HandlerInterfaces
{
    public interface IRegisterUserHandler
    {
        Task<RegisterUserResponseDto> Handle(
            RegisterUserRequestDto request,
            AccountType accountType,
            UserStatus userStatus,
            CancellationToken cancellationToken = default);
    }
}
