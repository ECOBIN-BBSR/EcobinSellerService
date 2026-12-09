using EcobinSellerService.Application.Interfaces.RepositoryInterfaces;
using EcobinSellerService.Domain.Entities;
using EcobinSellerService.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace EcobinSellerService.Infrastructure.Repositories
{
    public class PendingRegistrationRepository : IPendingRegistrationRepository
    {
        private readonly ApplicationDbContext _context;

        public PendingRegistrationRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(
            PendingRegistration registration,
            CancellationToken cancellationToken = default)
        {
            await _context.PendingRegistrations.AddAsync(
                registration,
                cancellationToken);
        }

        public async Task<PendingRegistration?> GetByChallengeAsync(
            Guid challengeId,
            CancellationToken cancellationToken = default)
        {
            return await _context.PendingRegistrations
                .FirstOrDefaultAsync(
                    x => x.ChallengeId == challengeId,
                    cancellationToken);
        }

        public Task DeleteAsync(
            PendingRegistration registration,
            CancellationToken cancellationToken = default)
        {
            _context.PendingRegistrations.Remove(registration);

            return Task.CompletedTask;
        }
    }
}
