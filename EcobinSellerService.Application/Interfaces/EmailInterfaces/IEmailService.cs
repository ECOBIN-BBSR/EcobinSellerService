using System;
using EcobinSellerService.Domain.Enums;

namespace EcobinSellerService.Application.Interfaces.EmailInterfaces;

public interface IEmailService
{
    Task SendUserStatusUpdateAsync(
        string to,
        string userName,
        UserStatus previousStatus,
        UserStatus newStatus,
        CancellationToken cancellationToken = default);
}
