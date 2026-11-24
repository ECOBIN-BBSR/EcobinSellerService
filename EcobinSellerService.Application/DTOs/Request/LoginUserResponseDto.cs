
using EcobinSellerService.Domain.Enums;

namespace EcobinSellerService.Application.DTOs.Request;

public class LoginUserResponseDto
{
    public string AccessToken { get; set; } = string.Empty;

    public string TokenType { get; set; } = "Bearer";

    public DateTime ExpiresAtUtc { get; set; }

    public string UserId { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public AccountType AccountType { get; set; }
}
