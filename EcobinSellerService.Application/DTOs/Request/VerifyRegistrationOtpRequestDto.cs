using System;
using System.Collections.Generic;
using System.Text;

namespace EcobinSellerService.Application.DTOs.Request
{
    public class VerifyRegistrationOtpRequestDto
    {
        public string Email { get; set; } = string.Empty;

        public Guid ChallengeId { get; set; }

        public string Otp { get; set; } = string.Empty;
    }
}
