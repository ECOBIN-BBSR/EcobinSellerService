
using EcobinSellerService.Application.DTOs.Request;
using EcobinSellerService.Application.Interfaces.HandlerInterfaces;
using EcobinSellerService.Application.Interfaces.RepositoryInterfaces;
using EcobinSellerService.Application.Interfaces.ServiceInterfaces;
using EcobinSellerService.Domain.Entities;

namespace EcobinSellerService.Application.Features;

public class LoginUserHandler : ILoginUserHandler
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly IUserRefreshTokenService _refreshTokenService;
    private readonly IUserRefreshTokenRepository _refreshTokenRepository;

    public LoginUserHandler(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IJwtTokenGenerator jwtTokenGenerator,
        IUserRefreshTokenService refreshTokenService,
        IUserRefreshTokenRepository refreshTokenRepository)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenGenerator = jwtTokenGenerator;
        _refreshTokenService = refreshTokenService;
        _refreshTokenRepository = refreshTokenRepository;
    }

    public async Task<LoginUserResult> Handle(
        LoginUserRequestDto request,
        CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        // Find user by email
        var user = await _userRepository.GetByEmailAsync(
            email,
            cancellationToken);

        if (user == null)
        {
            throw new UnauthorizedAccessException(
                "Invalid email or password.");
        }

        // Verify password
        var isPasswordValid = _passwordHasher.VerifyPassword(
            user,
            user.PasswordHash,
            request.Password);

        if (!isPasswordValid)
        {
            throw new UnauthorizedAccessException(
                "Invalid email or password.");
        }

        // Generate access token with AccountType role claim
        var generatedToken = _jwtTokenGenerator.GenerateToken(user);

        // Generate refresh token
        var refreshToken = _refreshTokenService.GenerateToken();

        var now = DateTime.UtcNow;

        var refreshTokenEntity = new UserRefreshToken
        {
            UserId = user.Id,
            TokenHash = _refreshTokenService.HashToken(refreshToken),
            TokenFamily = Guid.NewGuid().ToString(),
            ExpiresAt = now.AddDays(7),

            CreatedAt = now,
            CreatedBy = user.Email
        };

        // Save hashed refresh token
        await _refreshTokenRepository.AddAsync(
            refreshTokenEntity,
            cancellationToken);

        return new LoginUserResult
        {
            Response = new LoginUserResponseDto
            {
                AccessToken = generatedToken.Token,
                ExpiresAtUtc = generatedToken.ExpiresAtUtc,
                UserId = user.Id.ToString(),
                Name = user.Name,
                Email = user.Email,
                AccountType = user.AccountType
            },
            RefreshToken = refreshToken
        };
    }
}
