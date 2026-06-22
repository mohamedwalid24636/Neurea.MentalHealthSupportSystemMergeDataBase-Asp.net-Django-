using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Shared.ApiUserDtos
{
    public class ApiTherapistPatientsDetalisDto
    {

        public long id { get; set; }

        public string username { get; set; }

        public string fullname { get; set; }

        [StringLength(20)]
        public string mobile_phone { get; set; }


        [StringLength(1)]
        public string gender { get; set; }

        public DateOnly? birthday { get; set; }

        [StringLength(100)]
        public string profile_image { get; set; }
        public string mood_type { get; set; }
        public DateTimeOffset Mood_created_at { get; set; }

        public DateTimeOffset session_date { get; set; }

        public bool has_completed_survey { get; set; }
    }
}
