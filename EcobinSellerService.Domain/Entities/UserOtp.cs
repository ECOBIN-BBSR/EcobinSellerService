using EcobinSellerService.Domain.Enums;

namespace EcobinSellerService.Domain.Entities
{
    public class UserOtp : Base
    {
        public long Id { get; set; }

        public string Email { get; set; } = string.Empty;

        public string OtpHash { get; set; } = string.Empty;

        public OtpPurpose Purpose { get; set; }

        public Guid ChallengeId { get; set; }

        public DateTime ExpiresAt { get; set; }

        public DateTime? UsedAt { get; set; }

        public int FailedAttempts { get; set; }

        public bool IsUsed { get; set; }
    }
}
