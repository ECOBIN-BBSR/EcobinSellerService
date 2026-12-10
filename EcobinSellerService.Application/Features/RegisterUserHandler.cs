using EcobinSellerService.Application.DTOs.Request;
using EcobinSellerService.Application.Exceptions;
using EcobinSellerService.Application.Interfaces.HandlerInterfaces;
using EcobinSellerService.Application.Interfaces.RepositoryInterfaces;
using EcobinSellerService.Application.Interfaces.ServiceInterfaces;
using EcobinSellerService.Domain.Entities;
using EcobinSellerService.Domain.Enums;

namespace EcobinSellerService.Application.Features;

public class RegisterUserHandler : IRegisterUserHandler
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;

    public RegisterUserHandler(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
    }

    public async Task<RegisterUserResponseDto> Handle(
        RegisterUserRequestDto request,
        AccountType accountType,
        CancellationToken cancellationToken = default)
    {
        string email = request.Email.Trim().ToLowerInvariant();

        bool emailExists = await _userRepository.EmailExistsAsync(
            email, cancellationToken);

        if (emailExists)
        {
            throw new ConflictException(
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
            CreatedBy = email
        };

        await _userRepository.AddAsync(user, cancellationToken);

        await _userRepository.SaveChangesAsync(cancellationToken);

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
