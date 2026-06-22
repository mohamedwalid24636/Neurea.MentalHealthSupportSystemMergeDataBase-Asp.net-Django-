using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.ApiUserDtos
{
    public class TherapistDashboardDto
    {
        public int PatientsCount { get; set; }
        public decimal TotalEarnings { get; set; }
        public int CompletedSessionsCount { get; set; }
    }
}
