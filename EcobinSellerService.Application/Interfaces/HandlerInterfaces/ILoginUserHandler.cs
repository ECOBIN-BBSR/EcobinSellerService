using EcobinSellerService.Application.DTOs.Request;
using System;
using System.Collections.Generic;
using System.Text;

namespace EcobinSellerService.Application.Interfaces.HandlerInterfaces
{
    public interface ILoginUserHandler
    {
        Task<LoginUserResult> Handle(
            LoginUserRequestDto request,
            CancellationToken cancellationToken);
    }
}
