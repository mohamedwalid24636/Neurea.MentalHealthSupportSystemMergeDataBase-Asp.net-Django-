using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.ApiUserDtos
{
    public class ApiUpdateAccountRoleDto
    {
        public long id { get; set; }

        public RoleEnum role { get; set; }
    }
}
