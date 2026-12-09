
using EcobinSellerService.Application.DTOs.Request;
using EcobinSellerService.Application.Interfaces.HandlerInterfaces;
using EcobinSellerService.Application.Interfaces.RepositoryInterfaces;
using EcobinSellerService.Application.Interfaces.ServiceInterfaces;
using EcobinSellerService.Domain.Entities;
using EcobinSellerService.Domain.Enums;

namespace EcobinSellerService.Application.Features;

public class VerifyRegistrationOtpHandler : IVerifyRegistrationOtpHandler
{
    private const int MaxOtpAttempts = 5;

    private readonly IUserRepository _userRepository;
    private readonly IUserOtpRepository _otpRepository;
    private readonly IPendingRegistrationRepository _pendingRegistrationRepository;
    private readonly IOtpGenerator _otpGenerator;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly IUserRefreshTokenService _refreshTokenService;
    private readonly IUserRefreshTokenRepository _refreshTokenRepository;
    private readonly IUnitOfWork _unitOfWork;

    public VerifyRegistrationOtpHandler(
        IUserRepository userRepository,
        IUserOtpRepository otpRepository,
        IPendingRegistrationRepository pendingRegistrationRepository,
        IOtpGenerator otpGenerator,
        IJwtTokenGenerator jwtTokenGenerator,
        IUserRefreshTokenService refreshTokenService,
        IUserRefreshTokenRepository refreshTokenRepository,
        IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _otpRepository = otpRepository;
        _pendingRegistrationRepository = pendingRegistrationRepository;
        _otpGenerator = otpGenerator;
        _jwtTokenGenerator = jwtTokenGenerator;
        _refreshTokenService = refreshTokenService;
        _refreshTokenRepository = refreshTokenRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<LoginUserResult> Handle(
        VerifyRegistrationOtpRequestDto request,
        CancellationToken cancellationToken = default)
    {
        string email = request.Email.Trim().ToLowerInvariant();
        DateTime now = DateTime.UtcNow;

        // 1. Retrieve pending registration
        var registration =
            await _pendingRegistrationRepository.GetByChallengeAsync(
                request.ChallengeId,
                cancellationToken);

        if (registration == null ||
            !string.Equals(
                registration.Email,
                email,
                StringComparison.OrdinalIgnoreCase))
        {
            throw new UnauthorizedAccessException(
                "Invalid or expired registration request.");
        }

        // 2. Check registration expiry
        if (registration.ExpiresAt <= now)
        {
            throw new UnauthorizedAccessException(
                "Registration request has expired. Please register again.");
        }

        // 3. Retrieve OTP
        var otp = await _otpRepository.GetByChallengeAsync(
            request.ChallengeId,
            email,
            OtpPurpose.Registration,
            cancellationToken);

        if (otp == null || otp.IsUsed)
        {
            throw new UnauthorizedAccessException(
                "Invalid or expired OTP.");
        }

        // 4. Check OTP expiry
        if (otp.ExpiresAt <= now)
        {
            throw new UnauthorizedAccessException(
                "OTP has expired. Please request a new one.");
        }

        // 5. Check maximum attempts
        if (otp.FailedAttempts >= MaxOtpAttempts)
        {
            throw new UnauthorizedAccessException(
                "Maximum OTP attempts exceeded. Please request a new OTP.");
        }

        // 6. Verify OTP hash
        bool isValid = _otpGenerator.VerifyHash(
            request.Otp,
            otp.OtpHash);

        if (!isValid)
        {
            await _otpRepository.TryIncrementFailedAttemptsAsync(
                otp.Id,
                now,
                MaxOtpAttempts,
                cancellationToken);

            throw new UnauthorizedAccessException("Invalid OTP.");
        }

        // 7. Perform registration atomically
        return await _unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                // Atomically consume OTP.
                // Only one concurrent request can succeed here.
                bool consumed = await _otpRepository.TryConsumeAsync(
                    otp.Id,
                    DateTime.UtcNow,
                    MaxOtpAttempts,
                    ct);

                if (!consumed)
                {
                    throw new UnauthorizedAccessException(
                        "OTP is invalid, expired, or already used.");
                }

                // Check whether email was registered meanwhile
                bool emailExists = await _userRepository.EmailExistsAsync(
                    email,
                    ct);

                if (emailExists)
                {
                    throw new InvalidOperationException(
                        "A user with this email already exists.");
                }

                // 8. Create user
                User user = new()
                {
                    Name = registration.Name,
                    Address = registration.Address,
                    Email = registration.Email,
                    Phone = registration.Phone,
                    AccountType = registration.AccountType,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = email
                };

                await _userRepository.AddAsync(user, ct);

                // 9. Save user to generate database ID
                await _unitOfWork.SaveChangesAsync(ct);

                // 10. Generate JWT
                var generatedToken = _jwtTokenGenerator.GenerateToken(user);

                // 11. Generate refresh token
                string refreshToken = _refreshTokenService.GenerateToken();

                UserRefreshToken refreshTokenEntity = new()
                {
                    UserId = user.Id,
                    TokenHash = _refreshTokenService.HashToken(refreshToken),
                    TokenFamily = Guid.NewGuid().ToString(),
                    ExpiresAt = DateTime.UtcNow.AddDays(7),
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = email
                };

                // 12. Delete pending registration
                await _pendingRegistrationRepository.DeleteAsync(
                    registration,
                    ct);

                // 13. Store refresh token
                await _refreshTokenRepository.AddAsync(
                    refreshTokenEntity,
                    ct);

                // 14. Persist remaining changes
                await _unitOfWork.SaveChangesAsync(ct);

                // 15. Return authentication response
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
            },
            cancellationToken
        );
    }
}
