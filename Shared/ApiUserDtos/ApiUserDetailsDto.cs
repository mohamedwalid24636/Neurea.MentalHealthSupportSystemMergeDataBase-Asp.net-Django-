using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Shared.UserDto
{
    public class ApiUserDetailsDto
    {
        public long id { get; set; }

        [Required]
        [StringLength(128)]
        public string password { get; set; }

        public DateTimeOffset? last_login { get; set; }

        public bool is_superuser { get; set; }

        [Required]
        [StringLength(150)]
        public string username { get; set; }

        [Required]
        [StringLength(150)]
        public string first_name { get; set; }

        [Required]
        [StringLength(150)]
        public string last_name { get; set; }

        public bool is_staff { get; set; }

        public bool is_active { get; set; }

        public DateTimeOffset date_joined { get; set; }

        [StringLength(20)]
        public string mobile_phone { get; set; }

        [Required]
        [StringLength(254)]
        public string email { get; set; }

        [Required]
        [StringLength(20)]
        public string role { get; set; }

        [StringLength(1)]
        public string gender { get; set; }

        public DateOnly? birthday { get; set; }

        [StringLength(100)]
        public string profile_image { get; set; }

        public DateTimeOffset created_at { get; set; }

        public DateTimeOffset updated_at { get; set; }

    }
}
