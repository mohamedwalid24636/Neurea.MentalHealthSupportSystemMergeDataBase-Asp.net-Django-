using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.api_AvailabiltySlotDtsos
{
    public class ApiTherapistAvailabilitySlotsDetalisDto
    {
        public long Id { get; set; }

        public DateOnly Date { get; set; }

        public TimeOnly StartTime { get; set; }

        public bool IsBooked { get; set; }

        public long TherapistId { get; set; }
        public string TherapistName { get; set; }

        public long? PatientId { get; set; }
        public string? PatientName { get; set; }
    }
}
