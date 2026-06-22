using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.ApiUserDtos
{
    public class Api_Therapist_ReservedSessionsDto
    {
        public int SessionId { get; set; }
        public DateTimeOffset SessionDate { get; set; }
        public string Status { get; set; }
        public string ProgressLevel { get; set; }

        public long PatientId { get; set; } 

        public string PatientName { get; set; }
       
    }
}
