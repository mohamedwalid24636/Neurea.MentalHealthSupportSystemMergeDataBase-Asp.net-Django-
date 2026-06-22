using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Exceptions
{
    public class UnauthorizedException(string Message = "Invalid Email Or Password") : Exception(Message)
    {

    }
}
