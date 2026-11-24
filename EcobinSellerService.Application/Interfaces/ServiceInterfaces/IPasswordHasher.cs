using System;
using System.Collections.Generic;
using System.Text;
using EcobinSellerService.Domain.Entities;

namespace EcobinSellerService.Application.Interfaces.ServiceInterfaces
{
    public interface IPasswordHasher
    {
        string HashPassword(string password);

        bool VerifyPassword(
            User user,
            string hashedPassword,
            string providedPassword);
    }
}