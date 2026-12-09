using EcobinSellerService.Application.DTOs.Request;
using EcobinSellerService.Application.Interfaces.HandlerInterfaces;
using EcobinSellerService.Application.Interfaces.RepositoryInterfaces;
using EcobinSellerService.Application.Interfaces.ServiceInterfaces;
using EcobinSellerService.Domain.Entities;
using EcobinSellerService.Domain.Enums;

namespace EcobinSellerService.Application.Features;

public class RegisterUserHandler : IRegisterUserHandler
{
    private readonly IUserRepository _userRepository;
    private readonly IPendingRegistrationRepository _pendingRegistrationRepository;
    private readonly IUserOtpRepository _otpRepository;
    private readonly IOtpGenerator _otpGenerator;
    private readonly IOtpEmailSenderHandler _otpEmailSender;
    private readonly IUnitOfWork _unitOfWork;

    public RegisterUserHandler(
        IUserRepository userRepository,
        IPendingRegistrationRepository pendingRegistrationRepository,
        IUserOtpRepository otpRepository,
        IOtpGenerator otpGenerator,
        IOtpEmailSenderHandler otpEmailSender,
        IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _pendingRegistrationRepository = pendingRegistrationRepository;
        _otpRepository = otpRepository;
        _otpGenerator = otpGenerator;
        _otpEmailSender = otpEmailSender;
        _unitOfWork = unitOfWork;
    }

    public async Task<RegisterUserResponseDto> Handle(
        RegisterUserRequestDto request,
        AccountType accountType,
        CancellationToken cancellationToken = default)
    {
        string email = request.Email.Trim().ToLowerInvariant();

        bool emailExists = await _userRepository.EmailExistsAsync(
            email,
            cancellationToken);

        if (emailExists)
        {
            throw new InvalidOperationException(
                "A user with this email already exists.");
        }

        string otp = _otpGenerator.GenerateOtp();

        Guid challengeId = Guid.NewGuid();

        DateTime now = DateTime.UtcNow;

        PendingRegistration registration = new()
        {
            Name = request.Name.Trim(),
            Address = request.Address.Trim(),
            Email = email,
            Phone = request.Phone.Trim(),
            AccountType = accountType,
            ChallengeId = challengeId,
            ExpiresAt = now.AddMinutes(10),
            CreatedBy = email
        };

        UserOtp userOtp = new()
        {
            Email = email,
            OtpHash = _otpGenerator.GenerateHash(otp),
            Purpose = OtpPurpose.Registration,
            ChallengeId = challengeId,
            ExpiresAt = now.AddMinutes(5),
            CreatedBy = email
        };

        await _otpRepository.InvalidatePreviousOtpsAsync(
            email,
            OtpPurpose.Registration,
            cancellationToken);

        await _pendingRegistrationRepository.AddAsync(
            registration,
            cancellationToken);

        await _otpRepository.AddAsync(
            userOtp,
            cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _otpEmailSender.SendOtpAsync(
            email,
            otp,
            OtpPurpose.Registration,
            cancellationToken);

        return new RegisterUserResponseDto
        {
            Email = email,
            ChallengeId = challengeId
        };
    }
}