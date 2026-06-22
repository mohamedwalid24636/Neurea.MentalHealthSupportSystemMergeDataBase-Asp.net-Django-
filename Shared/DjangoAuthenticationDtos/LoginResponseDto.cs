using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.DjangoAuthenticationDtos
{
    public class LoginResponseDto
    {
        public string Refresh { get; set; }

        public string Access { get; set; }

        public AuthUserDto User { get; set; }
    }


}
