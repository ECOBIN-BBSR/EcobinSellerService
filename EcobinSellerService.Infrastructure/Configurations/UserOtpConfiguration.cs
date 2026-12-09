
using EcobinSellerService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EcobinSellerService.Infrastructure.Persistance.Configurations;

public class UserOtpConfiguration : IEntityTypeConfiguration<UserOtp>
{
    public void Configure(EntityTypeBuilder<UserOtp> builder)
    {
        builder.ToTable("user_otps");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Email)
            .IsRequired()
            .HasMaxLength(256);

        builder.Property(x => x.OtpHash)
            .IsRequired()
            .HasMaxLength(64);

        builder.Property(x => x.Purpose)
            .IsRequired();

        builder.Property(x => x.ChallengeId)
            .IsRequired();

        builder.Property(x => x.ExpiresAt)
            .IsRequired();

        builder.Property(x => x.FailedAttempts)
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(x => x.IsUsed)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(x => x.UsedAt)
            .IsRequired(false);

        // Every challenge ID must be unique.
        builder.HasIndex(x => x.ChallengeId)
            .IsUnique();

        // Supports lookup by email and OTP purpose.
        builder.HasIndex(x => new
        {
            x.Email,
            x.Purpose,
            x.IsUsed
        });

        // Supports expiry cleanup jobs.
        builder.HasIndex(x => x.ExpiresAt);
    }
}
