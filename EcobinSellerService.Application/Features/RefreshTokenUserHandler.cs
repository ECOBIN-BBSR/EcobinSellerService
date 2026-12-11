
using EcobinSellerService.Application.DTOs.Request;
using EcobinSellerService.Application.Interfaces.HandlerInterfaces;
using EcobinSellerService.Application.Interfaces.RepositoryInterfaces;
using EcobinSellerService.Application.Interfaces.ServiceInterfaces;
using EcobinSellerService.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace EcobinSellerService.Application.Features;

public class RefreshUserTokenHandler : IRefreshTokenUserHandler
{
    private readonly IUserRefreshTokenRepository _refreshTokenRepository;
    private readonly IUserRefreshTokenService _refreshTokenService;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly ILogger<RefreshUserTokenHandler> _logger;

    public RefreshUserTokenHandler(
        IUserRefreshTokenRepository refreshTokenRepository,
        IUserRefreshTokenService refreshTokenService,
        IJwtTokenGenerator jwtTokenGenerator,
        ILogger<RefreshUserTokenHandler> logger)
    {
        _refreshTokenRepository = refreshTokenRepository;
        _refreshTokenService = refreshTokenService;
        _jwtTokenGenerator = jwtTokenGenerator;
        _logger = logger;
    }

    public async Task<LoginUserResult> Handle(
        string refreshToken,
        CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;

        var tokenHash = _refreshTokenService.HashToken(refreshToken);

        var existingToken = await _refreshTokenRepository.GetByHashAsync(
            tokenHash,
            cancellationToken);

        if (existingToken == null)
        {
            _logger.LogWarning(
                "Refresh token validation failed: Token not found.");

            throw new UnauthorizedAccessException(
                "Invalid refresh token.");
        }

        // Detect refresh token reuse
        if (existingToken.RevokedAt != null)
        {
            _logger.LogWarning(
                "Refresh token reuse detected for UserId {UserId}. Revoking token family.",
                existingToken.UserId);

            await _refreshTokenRepository.RevokeFamilyAsync(
                existingToken.TokenFamily,
                now,
                cancellationToken);

            throw new UnauthorizedAccessException(
                "Refresh token reuse detected. Please log in again.");
        }

        // Check expiration
        if (existingToken.ExpiresAt <= now)
        {
            _logger.LogWarning(
                "Refresh token expired for UserId {UserId}.",
                existingToken.UserId);

            throw new UnauthorizedAccessException(
                "Refresh token has expired. Please log in again.");
        }

        // Generate replacement refresh token
        var newRefreshToken = _refreshTokenService.GenerateToken();

        var replacementToken = new UserRefreshToken
        {
            UserId = existingToken.UserId,
            TokenHash = _refreshTokenService.HashToken(newRefreshToken),
            TokenFamily = existingToken.TokenFamily,
            ExpiresAt = now.AddDays(7),

            CreatedAt = now,
            CreatedBy = existingToken.User.Email
        };

        // Atomically rotate the old token
        var rotated = await _refreshTokenRepository.RotateAsync(
            existingToken.Id,
            replacementToken,
            now,
            cancellationToken);

        if (!rotated)
        {
            _logger.LogWarning(
                "Refresh token rotation failed for UserId {UserId}.",
                existingToken.UserId);

            await _refreshTokenRepository.RevokeFamilyAsync(
                existingToken.TokenFamily,
                now,
                cancellationToken);

            throw new UnauthorizedAccessException(
                "Refresh token is no longer valid. Please log in again.");
        }

        // Generate new access token
        var generatedToken = _jwtTokenGenerator.GenerateToken(
            existingToken.User);

        _logger.LogInformation(
            "Access token and refresh token successfully renewed for UserId {UserId}.",
            existingToken.UserId);

        return new LoginUserResult
        {
            Response = new LoginUserResponseDto
            {
                AccessToken = generatedToken.Token,
                ExpiresAtUtc = generatedToken.ExpiresAtUtc,
                UserId = existingToken.User.Id.ToString(),
                Name = existingToken.User.Name,
                Email = existingToken.User.Email,
                AccountType = existingToken.User.AccountType
            },
            RefreshToken = newRefreshToken
        };
    }
}
