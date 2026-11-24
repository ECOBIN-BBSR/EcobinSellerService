using System;

namespace EcobinSellerService.Application.Interfaces.ServiceInterfaces;

public interface IUserRefreshTokenService
{
    string GenerateToken();

    string HashToken(string token);
}
