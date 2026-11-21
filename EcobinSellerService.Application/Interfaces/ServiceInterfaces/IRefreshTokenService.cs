using System;

namespace EcobinSellerService.Application.Interfaces.ServiceInterfaces;

public interface IRefreshTokenService
{
    string GenerateToken();

    string HashToken(string token);
}
