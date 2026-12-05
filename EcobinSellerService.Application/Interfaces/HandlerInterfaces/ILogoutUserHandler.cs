using System;
using System.Collections.Generic;
using System.Text;

namespace EcobinSellerService.Application.Interfaces.HandlerInterfaces
{
    public interface ILogoutUserHandler
    {
        Task Handle(
            string refreshToken,
            CancellationToken cancellationToken);
    }
}
