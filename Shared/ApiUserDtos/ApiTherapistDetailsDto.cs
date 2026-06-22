using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Shared.ApiUserDtos
{
    public class ApiTherapistDetailsDto
    {
        public long id { get; set; }

        public DateTimeOffset? last_login { get; set; }

        [Required]
        [StringLength(150)]
        public string username { get; set; }

        [Required]
        [StringLength(150)]
        public string first_name { get; set; }

        [Required]
        [StringLength(150)]
        public string last_name { get; set; }

        public bool is_active { get; set; }

        public DateTimeOffset date_joined { get; set; }

        [StringLength(20)]
        public string mobile_phone { get; set; }

        [Required]
        [StringLength(254)]
        public string email { get; set; }

        [StringLength(1)]
        public string gender { get; set; }

        public DateOnly? birthday { get; set; }

        [StringLength(100)]
        public string profile_image { get; set; }

        public DateTimeOffset created_at { get; set; }

        public DateTimeOffset updated_at { get; set; }
    }
}
