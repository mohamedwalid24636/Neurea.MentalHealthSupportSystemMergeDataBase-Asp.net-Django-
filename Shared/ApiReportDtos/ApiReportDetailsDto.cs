using Shared.UserDto;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Shared.ApiReportDtos
{
    public class ApiReportDetailsDto
    {
        public long id { get; set; }

        [Required]
        [StringLength(50)]
        public long primary_issue_id { get; set; }
        public string name { get; set; }
        public string code { get; set; }

        [Required]
        public string details { get; set; }

        public DateTimeOffset created_at { get; set; }







        public long user_id { get; set; }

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

  
        public string mobile_phone { get; set; }

       

    }
}
