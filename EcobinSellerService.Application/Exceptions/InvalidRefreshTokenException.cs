using System;
using System.Collections.Generic;
using System.Text;

namespace EcobinSellerService.Application.Exceptions
{
    public class InvalidRefreshTokenException : Exception
    {
        public InvalidRefreshTokenException(string message)
            : base(message)
        {
        }
    }
}
