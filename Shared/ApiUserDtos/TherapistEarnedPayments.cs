using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.ApiUserDtos
{

    public class TherapistEarnedPayments
    {
        public long PaymentId { get; set; }

        public decimal Amount { get; set; }

        public string Status { get; set; }

        public DateTimeOffset CreatedAt { get; set; }

        public long TherapistId { get; set; } // ✔ fixed

        public long PatientId { get; set; }

        public string? PatientName { get; set; } // ✔ nullable
    }

}
