using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.DjangoAuthenticationDtos
{
    public class RegisterResponseDto
    {
        public string Refresh { get; set; }

        public string Access { get; set; }

        public AuthUserDto User { get; set; }

        public string Message { get; set; }
    }
}
