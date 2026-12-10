
using EcobinSellerService.Application.Interfaces.HandlerInterfaces;
using EcobinSellerService.Application.Interfaces.RepositoryInterfaces;
using EcobinSellerService.Application.Interfaces.ServiceInterfaces;
using Microsoft.Extensions.Logging;

namespace EcobinSellerService.Application.Features;

public class LogoutUserHandler : ILogoutUserHandler
{
    private readonly IUserRefreshTokenRepository _refreshTokenRepository;
    private readonly IUserRefreshTokenService _refreshTokenService;
    private readonly ILogger<LogoutUserHandler> _logger;

    public LogoutUserHandler(
        IUserRefreshTokenRepository refreshTokenRepository,
        IUserRefreshTokenService refreshTokenService,
        ILogger<LogoutUserHandler> logger)
    {
        _refreshTokenRepository = refreshTokenRepository;
        _refreshTokenService = refreshTokenService;
        _logger = logger;
    }

    public async Task Handle(
        string refreshToken,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
            return;

        var tokenHash = _refreshTokenService.HashToken(refreshToken);

        var storedToken = await _refreshTokenRepository.GetByHashAsync(
            tokenHash,
            cancellationToken);

        if (storedToken == null || storedToken.RevokedAt != null)
            return;

        await _refreshTokenRepository.RevokeFamilyAsync(
            storedToken.TokenFamily,
            DateTime.UtcNow,
            cancellationToken);

        _logger.LogInformation(
            "User {UserId} logged out successfully. Refresh token family revoked.",
            storedToken.UserId);
    }
}
