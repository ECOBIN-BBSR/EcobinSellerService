
using EcobinSellerService.Domain.Entities;

namespace EcobinSellerService.Application.Interfaces.RepositoryInterfaces;

public interface IUserRepository
{
    Task<bool> EmailExistsAsync(
        string email,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        User user,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);

    Task<User?> GetByEmailAsync(
        string email,
        CancellationToken cancellationToken);

    Task<User?> GetByIdAsync(
        long id,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<User>> GetAllCollectorsAsync(
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<User>> GetAllUsersAsync(
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<User>> GetByIdsAsync(
        IReadOnlyCollection<long> ids,
        CancellationToken cancellationToken = default);  

    Task UpdateAsync(
        User user,
        CancellationToken cancellationToken = default);
}
