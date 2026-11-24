
using EcobinSellerService.Domain.Entities;

namespace EcobinSellerService.Application.Interfaces.RepositoryInterfaces;

public interface IUserRefreshTokenRepository
{
    Task AddAsync(
        UserRefreshToken refreshToken,
        CancellationToken cancellationToken);

    Task<UserRefreshToken?> GetByHashAsync(
        string tokenHash,
        CancellationToken cancellationToken);

    Task<bool> RotateAsync(
        long currentTokenId,
        UserRefreshToken replacementToken,
        DateTime now,
        CancellationToken cancellationToken);

    Task RevokeFamilyAsync(
        string tokenFamily,
        DateTime revokedAt,
        CancellationToken cancellationToken);
}
