using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Shared.ApiReportDtos
{
    public class ApiReportUpdateDto
    {
        [Key]
        public long id { get; set; }

        [Required]
        public string details { get; set; }

        public DateTimeOffset created_at { get; set; }

        public long user_id { get; set; }

        public long primary_issue_id { get; set; }
    }
}
