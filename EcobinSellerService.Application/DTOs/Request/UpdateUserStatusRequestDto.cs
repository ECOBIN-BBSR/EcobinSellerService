using System;
using EcobinSellerService.Domain.Enums;

namespace EcobinSellerService.Application.DTOs.Request;

public class UpdateUserStatusRequestDto
{
    public long Id {get; set;}
    public UserStatus UserStatus {get; set;}
    public string? ModifiedBy {get; set;}
}
