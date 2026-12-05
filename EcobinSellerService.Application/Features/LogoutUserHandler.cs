
using EcobinSellerService.Application.Interfaces.HandlerInterfaces;
using EcobinSellerService.Application.Interfaces.RepositoryInterfaces;
using EcobinSellerService.Application.Interfaces.ServiceInterfaces;

namespace EcobinSellerService.Application.Features;

public class LogoutUserHandler : ILogoutUserHandler
{
    private readonly IUserRefreshTokenRepository _refreshTokenRepository;
    private readonly IUserRefreshTokenService _refreshTokenService;

    public LogoutUserHandler(
        IUserRefreshTokenRepository refreshTokenRepository,
        IUserRefreshTokenService refreshTokenService)
    {
        _refreshTokenRepository = refreshTokenRepository;
        _refreshTokenService = refreshTokenService;
    }

    public async Task Handle(
        string refreshToken,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
            return;

        // Hash the incoming refresh token
        var tokenHash = _refreshTokenService.HashToken(refreshToken);

        // Find stored token using its hash
        var storedToken = await _refreshTokenRepository.GetByHashAsync(
            tokenHash,
            cancellationToken);

        if (storedToken == null || storedToken.RevokedAt != null)
            return;

        // Revoke the entire token family
        await _refreshTokenRepository.RevokeFamilyAsync(
            storedToken.TokenFamily,
            DateTime.UtcNow,
            cancellationToken);
    }
}
