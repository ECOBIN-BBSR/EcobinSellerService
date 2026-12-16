using System.Text.Json.Serialization;

namespace EcobinSellerService.Domain.Enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum UserStatus
{
    Pending = 1,
    Accept = 2,
    Reject = 3,
    Suspend = 4
}
