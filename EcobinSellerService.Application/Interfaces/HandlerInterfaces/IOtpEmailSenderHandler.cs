using EcobinSellerService.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace EcobinSellerService.Application.Interfaces.HandlerInterfaces
{
    public interface IOtpEmailSenderHandler
    {
        Task SendOtpAsync(
            string email,
            string otp,
            OtpPurpose purpose,
            CancellationToken cancellationToken = default);
    }
}
