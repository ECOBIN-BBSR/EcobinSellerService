using System;
using System.Collections.Generic;
using System.Text;

namespace EcobinSellerService.Application.Interfaces.ServiceInterfaces
{
    public interface IOtpGenerator
    {
        string GenerateOtp();

        string GenerateHash(string otp);

        bool VerifyHash(string otp, string hash);
    }
}
