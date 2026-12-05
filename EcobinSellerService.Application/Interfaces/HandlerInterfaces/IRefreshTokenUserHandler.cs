using EcobinSellerService.Application.DTOs.Request;
using System;
using System.Collections.Generic;
using System.Text;

namespace EcobinSellerService.Application.Interfaces.HandlerInterfaces
{
    public interface IRefreshTokenUserHandler
    {
        Task<LoginUserResult> Handle(
            string refreshToken,
            CancellationToken cancellationToken);
    }
}
