using EcobinSellerService.Application.DTOs.Request;
using System;
using System.Collections.Generic;
using System.Text;

namespace EcobinSellerService.Application.Interfaces.HandlerInterfaces
{
    public interface IVerifyRegistrationOtpHandler
    {
        Task<LoginUserResult> Handle(
            VerifyRegistrationOtpRequestDto request,
            CancellationToken cancellationToken = default);
    }
}
