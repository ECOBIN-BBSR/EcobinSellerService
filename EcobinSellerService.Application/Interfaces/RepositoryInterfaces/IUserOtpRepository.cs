using EcobinSellerService.Domain.Entities;
using EcobinSellerService.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace EcobinSellerService.Application.Interfaces.RepositoryInterfaces
{
    public interface IUserOtpRepository
    {
        Task AddAsync(
            UserOtp otp,
            CancellationToken cancellationToken = default);

        Task<UserOtp?> GetByChallengeAsync(
            Guid challengeId,
            string email,
            OtpPurpose purpose,
            CancellationToken cancellationToken = default);

        Task InvalidatePreviousOtpsAsync(
            string email,
            OtpPurpose purpose,
            CancellationToken cancellationToken = default);

        Task<bool> TryConsumeAsync(
            long otpId,
            DateTime now,
            int maxAttempts,
            CancellationToken cancellationToken = default);

        Task<bool> TryIncrementFailedAttemptsAsync(
            long otpId,
            DateTime now,
            int maxAttempts,
            CancellationToken cancellationToken = default);
    }
}
