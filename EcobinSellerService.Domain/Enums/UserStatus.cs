using System.Text.Json.Serialization;

namespace EcobinSellerService.Domain.Enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum UserStatus
{
    Pending = 1,
    Active = 2,
    Rejected = 3,
    Suspended = 4
}
