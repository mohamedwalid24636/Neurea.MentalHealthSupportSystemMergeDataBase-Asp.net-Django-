using Shared.UserDto;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Shared.ApiAlertDtos
{
    public class ApiAlertDetailsDto
    {
        [Key]
        public int alert_id { get; set; }

        [Required]
        public string message { get; set; }

        [Required]
        [StringLength(20)]
        public string type { get; set; }

        public DateTimeOffset created_at { get; set; }

        

        public long user_id { get; set; }
        public string username { get; set; }
        public string first_name { get; set; }
        public string last_name { get; set; }
        public string role { get; set; }
        public string mobile_phone { get; set; }
        public bool is_active { get; set; }
        

    }
}
