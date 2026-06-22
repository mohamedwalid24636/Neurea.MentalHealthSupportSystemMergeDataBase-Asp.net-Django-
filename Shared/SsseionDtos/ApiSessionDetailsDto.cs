using Shared.Enums;
using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;

namespace Shared.SsseionDtos
{
    public class ApiSessionDetailsDto
    {
        public DateTimeOffset created_at { get; set; }

        public int session_id { get; set; }

        public string meeting_link { get; set; }

        public string status { get; set; }

        public string progress_level { get; set; }

        public DateTimeOffset session_date { get; set; }

        public string report { get; set; }

        public bool attendance { get; set; }

        public int? alert_id { get; set; }

        public long patient_id { get; set; }

        public long therapist_id { get; set; }
    }
}
