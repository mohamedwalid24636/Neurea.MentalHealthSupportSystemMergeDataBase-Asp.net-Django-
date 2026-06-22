using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Exceptions
{
    public class CreateUserBadRequestException(List<string> Errors) : Exception("Validation Failed")
    {
        public List<string> Errors { get; } = Errors;


    }
}
