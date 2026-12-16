
using EcobinSellerService.Application.DTOs.Request;
using EcobinSellerService.Application.Interfaces.HandlerInterfaces;
using EcobinSellerService.Application.Interfaces.RepositoryInterfaces;
using EcobinSellerService.Application.Interfaces.ServiceInterfaces;
using EcobinSellerService.Domain.Entities;
using EcobinSellerService.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace EcobinSellerService.Application.Features;

public class LoginUserHandler : ILoginUserHandler
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly IUserRefreshTokenService _refreshTokenService;
    private readonly IUserRefreshTokenRepository _refreshTokenRepository;
    private readonly ILogger<LoginUserHandler> _logger;

    public LoginUserHandler(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IJwtTokenGenerator jwtTokenGenerator,
        IUserRefreshTokenService refreshTokenService,
        IUserRefreshTokenRepository refreshTokenRepository,
        ILogger<LoginUserHandler> logger)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenGenerator = jwtTokenGenerator;
        _refreshTokenService = refreshTokenService;
        _refreshTokenRepository = refreshTokenRepository;
        _logger = logger;
    }

    public async Task<LoginUserResult> Handle(
        LoginUserRequestDto request,
        CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var user = await _userRepository.GetByEmailAsync(
            email,
            cancellationToken);

        if (user == null)
        {
            _logger.LogWarning(
                "Login failed: No account found for the supplied email.");

            throw new UnauthorizedAccessException(
                "Invalid email or password.");
        }

        var isPasswordValid = _passwordHasher.VerifyPassword(
            user,
            user.PasswordHash,
            request.Password);

        if (!isPasswordValid)
        {
            _logger.LogWarning(
                "Login failed for UserId {UserId}: Invalid password.",
                user.Id);

            throw new UnauthorizedAccessException(
                "Invalid email or password.");
        }

        if (user.UserStatus != UserStatus.Active)
        {
            _logger.LogWarning(
                "Login denied for UserId {UserId}: Account status is {Status}.",
                user.Id,
                user.UserStatus);

            throw new UnauthorizedAccessException(
                user.UserStatus switch
                {
                    UserStatus.Pending =>
                        "Your account is awaiting SuperAdmin approval.",

                    UserStatus.Rejected =>
                        "Your account registration has been rejected.",

                    UserStatus.Suspended =>
                        "Your account has been suspended.",

                    _ => "Your account is not active."
                });
        }

        var generatedToken = _jwtTokenGenerator.GenerateToken(user);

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

        await _refreshTokenRepository.AddAsync(
            refreshTokenEntity,
            cancellationToken);

        _logger.LogInformation(
            "User {UserId} logged in successfully.",
            user.Id);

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
