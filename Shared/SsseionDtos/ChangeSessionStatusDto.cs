using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.SsseionDtos
{
    public class ChangeSessionStatusDto
    {
        public int SessionId { get; set; }

        public string Status { get; set; }
    }
}
