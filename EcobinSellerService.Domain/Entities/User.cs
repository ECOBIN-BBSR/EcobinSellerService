
using EcobinSellerService.Domain.Enums;

namespace EcobinSellerService.Domain.Entities;

public class User : Base
{
    public long Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public AccountType AccountType { get; set; }

    public UserStatus UserStatus {get; set;} = UserStatus.Pending;
}
