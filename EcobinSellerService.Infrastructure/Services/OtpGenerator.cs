using EcobinSellerService.Application.Interfaces.ServiceInterfaces;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace EcobinSellerService.Infrastructure.Services
{
    public class OtpGenerator : IOtpGenerator
    {
        private readonly byte[] _secret;

        public OtpGenerator(IConfiguration configuration)
        {
            string secret = configuration["Otp:HashSecret"]
                ?? throw new InvalidOperationException(
                    "OTP hash secret is not configured.");

            _secret = Encoding.UTF8.GetBytes(secret);
        }

        public string GenerateOtp()
        {
            int otp = RandomNumberGenerator.GetInt32(0, 1_000_000);

            return otp.ToString("D6");
        }

        public string GenerateHash(string otp)
        {
            using var hmac = new HMACSHA256(_secret);

            byte[] hash = hmac.ComputeHash(
                Encoding.UTF8.GetBytes(otp));

            return Convert.ToHexString(hash);
        }

        public bool VerifyHash(string otp, string hash)
        {
            byte[] expected = Convert.FromHexString(
                GenerateHash(otp));

            byte[] actual;

            try
            {
                actual = Convert.FromHexString(hash);
            }
            catch (FormatException)
            {
                return false;
            }

            return CryptographicOperations.FixedTimeEquals(
                expected,
                actual);
        }
    }
}
