using EcobinSellerService.Application.DTOs.Request;
using System;
using System.Collections.Generic;
using System.Text;

namespace EcobinSellerService.Application.Interfaces.HandlerInterfaces
{
    public interface IVerifyLoginOtpHandler
    {
        Task<LoginUserResult> Handle(
            VerifyLoginOtpRequestDto request,
            CancellationToken cancellationToken = default);
    }
}
