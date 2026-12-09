
using EcobinSellerService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EcobinSellerService.Infrastructure.Persistance;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();

    public DbSet<UserRefreshToken> UserRefreshTokens
        => Set<UserRefreshToken>();

    public DbSet<UserOtp> UserOtps => Set<UserOtp>();

    public DbSet<PendingRegistration> PendingRegistrations
        => Set<PendingRegistration>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(ApplicationDbContext).Assembly);
    }
}
