using EcobinSellerService.Application.DTOs.Request;
using EcobinSellerService.Application.Interfaces.EmailInterfaces;
using EcobinSellerService.Application.Interfaces.HandlerInterfaces;
using EcobinSellerService.Application.Interfaces.RepositoryInterfaces;
using EcobinSellerService.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace EcobinSellerService.Application.Features;

public class UpdateUserStatusHandler : IUpdateUserStatusHandler
{
    private readonly IUserRepository _userRepository;
    private readonly IEmailService _emailService;
    private readonly ILogger<UpdateUserStatusHandler> _logger;

    public UpdateUserStatusHandler(
        IUserRepository userRepository,
        IEmailService emailService,
        ILogger<UpdateUserStatusHandler> logger)
    {
        _userRepository = userRepository;
        _emailService = emailService;
        _logger = logger;
    }

    public async Task Handle(
        UpdateUserStatusRequestDto request,
        CancellationToken cancellationToken)
    {
        if (!Enum.IsDefined(typeof(UserStatus), request.UserStatus))
        {
            throw new ArgumentException("Invalid user status.");
        }

        var user = await _userRepository.GetByIdAsync(
            request.Id,
            cancellationToken);

        if (user == null)
        {
            throw new KeyNotFoundException("User not found.");
        }

        var previousStatus = user.UserStatus;
        var newStatus = request.UserStatus;

        if (previousStatus == newStatus)
            return;

        user.UserStatus = newStatus;
        user.ModifiedAt = DateTime.UtcNow;
        user.ModifiedBy = request.ModifiedBy;

        await _userRepository.UpdateAsync(
            user,
            cancellationToken);

        try
        {
            await _emailService.SendUserStatusUpdateAsync(
                user.Email,
                user.Name,
                previousStatus,
                newStatus,
                cancellationToken);
        }
        catch (OperationCanceledException)
            when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to send status update email to user {UserId}",
                user.Id);
        }
    }
}