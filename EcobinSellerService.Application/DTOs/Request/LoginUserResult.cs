
using EcobinSellerService.Application.DTOs.Request;

namespace EcobinSellerService.Application.DTOs.Request;

public class LoginUserResult
{
    public LoginUserResponseDto Response { get; set; } = new();

    public string RefreshToken { get; set; } = string.Empty;
}
