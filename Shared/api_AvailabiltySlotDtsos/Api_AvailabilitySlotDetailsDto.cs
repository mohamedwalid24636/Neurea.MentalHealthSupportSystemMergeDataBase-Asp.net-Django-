using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.AvailabiltySlotDtsos
{
    public class Api_AvailabilitySlotDetailsDto
    {
        public long id { get; set; }

        public DateOnly date { get; set; }

        public TimeOnly start_time { get; set; }

        public bool is_booked { get; set; }

        public long? patient_id { get; set; }

        public long therapist_id { get; set; }
    }
}
