using Shared.UserDto;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Shared
{
    public class ApiContactMessageDetailsDto
    {
        [Key]
        public long id { get; set; }

        [Required]
        public string? message { get; set; }

        [StringLength(100)]
        public string? screenshot { get; set; }

        public DateTimeOffset created_at { get; set; }

        public long category_id { get; set; }
        public string? name { get; set; }
        public string? code { get; set; }



        public long user_id { get; set; }
        public string? username { get; set; }
        public string first_name { get; set; }
        public string last_name { get; set; }
        public bool? is_active { get; set; }
        public string? mobile_phone { get; set; }
        public string? role { get; set; }
       
    }
}
