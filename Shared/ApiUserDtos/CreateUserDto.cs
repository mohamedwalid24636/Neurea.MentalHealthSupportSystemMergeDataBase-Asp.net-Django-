using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.UserDto
{
    public class CreateUserDto
    {
        public string Name { get; set; }
        public IFormFile? Image { get; set; }
    }
}
