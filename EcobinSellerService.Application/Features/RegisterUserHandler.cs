
using EcobinSellerService.Application.DTOs.Request;
using EcobinSellerService.Application.Interfaces.HandlerInterfaces;
using EcobinSellerService.Application.Interfaces.RepositoryInterfaces;
using EcobinSellerService.Application.Interfaces.ServiceInterfaces;
using EcobinSellerService.Domain.Entities;
using EcobinSellerService.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace EcobinSellerService.Application.Features;

public class RegisterUserHandler : IRegisterUserHandler
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ILogger<RegisterUserHandler> _logger;

    public RegisterUserHandler(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        ILogger<RegisterUserHandler> logger)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _logger = logger;
    }

    public async Task<RegisterUserResponseDto> Handle(
        RegisterUserRequestDto request,
        AccountType accountType,
        UserStatus userStatus,
        CancellationToken cancellationToken = default)
    {
        string email = request.Email.Trim().ToLowerInvariant();

        bool emailExists = await _userRepository.EmailExistsAsync(
            email, cancellationToken);

        if (emailExists)
        {
            _logger.LogWarning(
                "Registration failed because an account with the supplied email already exists. AccountType: {AccountType}",
                accountType);

            throw new InvalidOperationException(
                "A user with this email already exists.");
        }

        string passwordHash = _passwordHasher.HashPassword(
            request.Password);

        User user = new()
        {
            Name = request.Name.Trim(),
            Address = request.Address.Trim(),
            Email = email,
            Phone = request.Phone.Trim(),
            PasswordHash = passwordHash,
            AccountType = accountType,
            UserStatus = userStatus,
            CreatedBy = email
        };

        await _userRepository.AddAsync(user, cancellationToken);

        await _userRepository.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "User {UserId} successfully registered. AccountType: {AccountType}",
            user.Id,
            user.AccountType);

        return new RegisterUserResponseDto
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            Phone = user.Phone,
            CreatedAt = user.CreatedAt
        };
    }
}
