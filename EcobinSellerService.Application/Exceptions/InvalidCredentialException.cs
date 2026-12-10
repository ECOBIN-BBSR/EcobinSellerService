using System;
using System.Collections.Generic;
using System.Text;

namespace EcobinSellerService.Application.Exceptions
{
    public class InvalidCredentialsException : Exception
    {
        public InvalidCredentialsException()
            : base("Invalid email or password.")
        {
        }
    }
}
