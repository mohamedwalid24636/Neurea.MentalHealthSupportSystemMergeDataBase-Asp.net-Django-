using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.SsseionDtos
{
    public class ChangeAttendanceDto
    {
        public int SessionId { get; set; }

        public bool Attendance { get; set; }
    }
}
