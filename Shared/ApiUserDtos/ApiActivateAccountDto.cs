using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.ApiUserDtos
{
    public class ApiActivateAccountDto
    {
        public long id { get; set; }
        public bool is_active { get; set; }
    }
}
