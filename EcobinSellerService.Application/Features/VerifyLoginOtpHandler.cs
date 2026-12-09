using EcobinSellerService.Application.DTOs.Request;
using EcobinSellerService.Application.Interfaces.HandlerInterfaces;
using EcobinSellerService.Application.Interfaces.RepositoryInterfaces;
using EcobinSellerService.Application.Interfaces.ServiceInterfaces;
using EcobinSellerService.Domain.Entities;
using EcobinSellerService.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace EcobinSellerService.Application.Features
{
    public class VerifyLoginOtpHandler : IVerifyLoginOtpHandler
    {
        private const int MaxOtpAttempts = 5;

        private readonly IUserRepository _userRepository;
        private readonly IUserOtpRepository _otpRepository;
        private readonly IOtpGenerator _otpGenerator;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;
        private readonly IUserRefreshTokenService _refreshTokenService;
        private readonly IUserRefreshTokenRepository _refreshTokenRepository;
        private readonly IUnitOfWork _unitOfWork;

        public VerifyLoginOtpHandler(
            IUserRepository userRepository,
            IUserOtpRepository otpRepository,
            IOtpGenerator otpGenerator,
            IJwtTokenGenerator jwtTokenGenerator,
            IUserRefreshTokenService refreshTokenService,
            IUserRefreshTokenRepository refreshTokenRepository,
            IUnitOfWork unitOfWork)
        {
            _userRepository = userRepository;
            _otpRepository = otpRepository;
            _otpGenerator = otpGenerator;
            _jwtTokenGenerator = jwtTokenGenerator;
            _refreshTokenService = refreshTokenService;
            _refreshTokenRepository = refreshTokenRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<LoginUserResult> Handle(
            VerifyLoginOtpRequestDto request,
            CancellationToken cancellationToken = default)
        {
            var email = request.Email.Trim().ToLowerInvariant();
            var now = DateTime.UtcNow;

            // 1. Retrieve OTP
            var otpEntity = await _otpRepository.GetByChallengeAsync(
                request.ChallengeId,
                email,
                OtpPurpose.Login,
                cancellationToken);

            if (otpEntity == null || otpEntity.IsUsed)
            {
                throw new UnauthorizedAccessException("Invalid or expired OTP.");
            }

            // 2. Check expiry
            if (otpEntity.ExpiresAt <= now)
            {
                throw new UnauthorizedAccessException(
                    "OTP has expired. Please request a new one.");
            }

            // 3. Check attempt limit
            if (otpEntity.FailedAttempts >= MaxOtpAttempts)
            {
                throw new UnauthorizedAccessException(
                    "Maximum OTP attempts exceeded. Please request a new one.");
            }

            // 4. Verify OTP
            bool isOtpValid = _otpGenerator.VerifyHash(
                request.Otp,
                otpEntity.OtpHash);

            if (!isOtpValid)
            {
                await _otpRepository.TryIncrementFailedAttemptsAsync(
                    otpEntity.Id,
                    now,
                    MaxOtpAttempts,
                    cancellationToken);

                throw new UnauthorizedAccessException("Invalid OTP.");
            }

            // 5. Retrieve user
            var user = await _userRepository.GetByEmailAsync(
                email,
                cancellationToken);

            if (user == null)
            {
                throw new UnauthorizedAccessException(
                    "Unable to authenticate user.");
            }

            // 6. Consume OTP and create refresh token atomically
            return await _unitOfWork.ExecuteInTransactionAsync(
                async ct =>
                {
                    bool consumed = await _otpRepository.TryConsumeAsync(
                        otpEntity.Id,
                        DateTime.UtcNow,
                        MaxOtpAttempts,
                        ct);

                    if (!consumed)
                    {
                        throw new UnauthorizedAccessException(
                            "OTP is invalid, expired, or already used.");
                    }

                    var generatedToken = _jwtTokenGenerator.GenerateToken(user);

                    string refreshToken = _refreshTokenService.GenerateToken();

                    UserRefreshToken refreshTokenEntity = new()
                    {
                        UserId = user.Id,
                        TokenHash = _refreshTokenService.HashToken(refreshToken),
                        TokenFamily = Guid.NewGuid().ToString(),
                        ExpiresAt = DateTime.UtcNow.AddDays(7),
                        CreatedAt = DateTime.UtcNow,
                        CreatedBy = user.Email
                    };

                    await _refreshTokenRepository.AddAsync(
                        refreshTokenEntity,
                        ct);

                    await _unitOfWork.SaveChangesAsync(ct);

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
                cancellationToken);
        }
    }
}
