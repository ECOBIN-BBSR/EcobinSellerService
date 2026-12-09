using EcobinSellerService.Application.DTOs.Request;
using EcobinSellerService.Application.Interfaces.HandlerInterfaces;
using EcobinSellerService.Application.Interfaces.RepositoryInterfaces;
using EcobinSellerService.Application.Interfaces.ServiceInterfaces;
using EcobinSellerService.Domain.Entities;
using EcobinSellerService.Domain.Enums;

namespace EcobinSellerService.Application.Features;

public class LoginUserHandler : ILoginUserHandler
{
    private readonly IUserRepository _userRepository;
    private readonly IUserOtpRepository _otpRepository;
    private readonly IOtpGenerator _otpGenerator;
    private readonly IOtpEmailSenderHandler _otpEmailSender;
    private readonly IUnitOfWork _unitOfWork;

    public LoginUserHandler(
        IUserRepository userRepository,
        IUserOtpRepository otpRepository,
        IOtpGenerator otpGenerator,
        IOtpEmailSenderHandler otpEmailSender,
        IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _otpRepository = otpRepository;
        _otpGenerator = otpGenerator;
        _otpEmailSender = otpEmailSender;
        _unitOfWork = unitOfWork;
    }

    public async Task<LoginUserOtpResponseDto> Handle(
        LoginUserOtpRequestDto request,
        CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var user = await _userRepository.GetByEmailAsync(
            email,
            cancellationToken);

        // Generic response prevents account enumeration.
        if (user == null)
        {
            return new LoginUserOtpResponseDto
            {
                Email = email,
                ChallengeId = Guid.NewGuid()
            };
        }

        var otp = _otpGenerator.GenerateOtp();
        var challengeId = Guid.NewGuid();
        var now = DateTime.UtcNow;

        var otpEntity = new UserOtp
        {
            Email = email,
            OtpHash = _otpGenerator.GenerateHash(otp),
            Purpose = OtpPurpose.Login,
            ChallengeId = challengeId,
            ExpiresAt = now.AddMinutes(5),
            FailedAttempts = 0,
            IsUsed = false,
            CreatedAt = now,
            CreatedBy = email
        };

        await _otpRepository.InvalidatePreviousOtpsAsync(
            email,
            OtpPurpose.Login,
            cancellationToken);

        await _otpRepository.AddAsync(
            otpEntity,
            cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _otpEmailSender.SendOtpAsync(
            email,
            otp,
            OtpPurpose.Login,
            cancellationToken);

        return new LoginUserOtpResponseDto
        {
            Email = email,
            ChallengeId = challengeId
        };
    }
}