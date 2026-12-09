using EcobinSellerService.Application.Interfaces.RepositoryInterfaces;
using EcobinSellerService.Domain.Entities;
using EcobinSellerService.Domain.Enums;
using EcobinSellerService.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace EcobinSellerService.Infrastructure.Repositories
{
    public class UserOtpRepository : IUserOtpRepository
    {
        private readonly ApplicationDbContext _context;

        public UserOtpRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(
            UserOtp otp,
            CancellationToken cancellationToken = default)
        {
            await _context.UserOtps.AddAsync(
                otp,
                cancellationToken);
        }

        public async Task<UserOtp?> GetByChallengeAsync(
            Guid challengeId,
            string email,
            OtpPurpose purpose,
            CancellationToken cancellationToken = default)
        {
            return await _context.UserOtps
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    x => x.ChallengeId == challengeId
                         && x.Email == email
                         && x.Purpose == purpose,
                    cancellationToken);
        }

        public async Task InvalidatePreviousOtpsAsync(
            string email,
            OtpPurpose purpose,
            CancellationToken cancellationToken = default)
        {
            var now = DateTime.UtcNow;

            var activeOtps = await _context.UserOtps
                .Where(x =>
                    x.Email == email &&
                    x.Purpose == purpose &&
                    !x.IsUsed &&
                    x.ExpiresAt > now)
                .ToListAsync(cancellationToken);

            foreach (var otp in activeOtps)
            {
                otp.IsUsed = true;
                otp.UsedAt = now;
            }
        }

        public async Task<bool> TryConsumeAsync(
            long otpId,
            DateTime now,
            int maxAttempts,
            CancellationToken cancellationToken = default)
        {
            var affectedRows = await _context.UserOtps
                .Where(x =>
                    x.Id == otpId &&
                    !x.IsUsed &&
                    x.ExpiresAt > now &&
                    x.FailedAttempts < maxAttempts)
                .ExecuteUpdateAsync(
                    setters => setters
                        .SetProperty(x => x.IsUsed, true)
                        .SetProperty(x => x.UsedAt, now),
                    cancellationToken);

            return affectedRows == 1;
        }

        public async Task<bool> TryIncrementFailedAttemptsAsync(
            long otpId,
            DateTime now,
            int maxAttempts,
            CancellationToken cancellationToken = default)
        {
            var affectedRows = await _context.UserOtps
                .Where(x =>
                    x.Id == otpId &&
                    !x.IsUsed &&
                    x.ExpiresAt > now &&
                    x.FailedAttempts < maxAttempts)
                .ExecuteUpdateAsync(
                    setters => setters
                        .SetProperty(
                            x => x.FailedAttempts,
                            x => x.FailedAttempts + 1),
                    cancellationToken);

            return affectedRows == 1;
        }
    }
}
