using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.AvailabiltySlotDtsos
{
    public class Api_AvailabilitySlotCreateDto
    {

        public DateOnly date { get; set; }

        public TimeOnly start_time { get; set; }

        public long therapist_id { get; set; }
    }
}
