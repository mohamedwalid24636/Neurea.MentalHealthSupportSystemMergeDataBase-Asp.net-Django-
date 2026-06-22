using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Shared.ApiReportDtos
{
    public class ApiCreateContactMessageDto
    {

        [Required]
        public string message { get; set; }

        [StringLength(100)]
        public string screenshot { get; set; }

        public DateTimeOffset created_at { get; set; }

        public long category_id { get; set; }

        public long user_id { get; set; }
    }
}
