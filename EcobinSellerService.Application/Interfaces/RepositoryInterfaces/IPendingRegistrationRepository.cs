using EcobinSellerService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace EcobinSellerService.Application.Interfaces.RepositoryInterfaces
{
    public interface IPendingRegistrationRepository
    {
        Task AddAsync(
            PendingRegistration registration,
            CancellationToken cancellationToken = default);

        Task<PendingRegistration?> GetByChallengeAsync(
            Guid challengeId,
            CancellationToken cancellationToken = default);

        Task DeleteAsync(
            PendingRegistration registration,
            CancellationToken cancellationToken = default);
    }
}
