
using EcobinSellerService.Application.DTOs.Request;
using EcobinSellerService.Application.Exceptions;
using EcobinSellerService.Application.Interfaces.HandlerInterfaces;
using EcobinSellerService.Application.Interfaces.RepositoryInterfaces;
using EcobinSellerService.Application.Interfaces.ServiceInterfaces;
using EcobinSellerService.Domain.Entities;

namespace EcobinSellerService.Application.Features;

public class RefreshUserTokenHandler : IRefreshTokenUserHandler
{
    private readonly IUserRefreshTokenRepository _refreshTokenRepository;
    private readonly IUserRefreshTokenService _refreshTokenService;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public RefreshUserTokenHandler(
        IUserRefreshTokenRepository refreshTokenRepository,
        IUserRefreshTokenService refreshTokenService,
        IJwtTokenGenerator jwtTokenGenerator)
    {
        _refreshTokenRepository = refreshTokenRepository;
        _refreshTokenService = refreshTokenService;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<LoginUserResult> Handle(
        string refreshToken,
        CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;

        // Hash the token received from the browser
        var tokenHash = _refreshTokenService.HashToken(refreshToken);

        // Find the token and its associated user
        var existingToken = await _refreshTokenRepository.GetByHashAsync(
            tokenHash,
            cancellationToken);

        if (existingToken == null)
        {
            throw new InvalidRefreshTokenException(
                "Invalid refresh token.");
        }

        // A previously rotated token is being reused.
        // Revoke all tokens belonging to that login session.
        if (existingToken.RevokedAt != null)
        {
            await _refreshTokenRepository.RevokeFamilyAsync(
                existingToken.TokenFamily,
                now,
                cancellationToken);

            throw new InvalidRefreshTokenException(
                "Refresh token reuse detected. Please log in again.");
        }

        if (existingToken.ExpiresAt <= now)
        {
            throw new InvalidRefreshTokenException(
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
            await _refreshTokenRepository.RevokeFamilyAsync(
                existingToken.TokenFamily,
                now,
                cancellationToken);

            throw new InvalidRefreshTokenException(
                "Refresh token is no longer valid. Please log in again.");
        }

        // Generate a new access token
        var generatedToken = _jwtTokenGenerator.GenerateToken(
            existingToken.User);

        return new LoginUserResult
        {
            Response = new LoginUserResponseDto
            {
                AccessToken = generatedToken.Token,
                ExpiresAtUtc = generatedToken.ExpiresAtUtc,
                UserId = existingToken.User.Id.ToString(),
                Name = existingToken.User.Name,
                Email = existingToken.User.Email
            },
            RefreshToken = newRefreshToken
        };
    }
}
