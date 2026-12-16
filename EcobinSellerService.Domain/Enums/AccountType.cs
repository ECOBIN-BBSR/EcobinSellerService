using System;
using System.Text.Json.Serialization;

namespace EcobinSellerService.Domain.Enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum AccountType
{
    Seller = 1,
    Collector = 2,
    SuperAdmin = 3,
    DeliveryBoy = 4
}
