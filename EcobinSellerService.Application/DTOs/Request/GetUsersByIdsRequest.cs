using System;

namespace EcobinSellerService.Application.DTOs.Request;

public class GetUsersByIdsRequest
{
    public List<long> UserIds { get; set; } = [];
}
