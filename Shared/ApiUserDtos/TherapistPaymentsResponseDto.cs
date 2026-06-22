using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.ApiUserDtos
{
    public class TherapistPaymentsResponseDto
    {
        public decimal TotalEarnings { get; set; }
        public List<TherapistEarnedPayments> Payments { get; set; } = new List<TherapistEarnedPayments>();
    }
}
