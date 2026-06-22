using System;
using System.ComponentModel.DataAnnotations;

namespace Shared.ApiReportDtos
{
    public class ApiReportCreateDto
    {

        [Required]
        public string details { get; set; }

        public DateTimeOffset created_at { get; set; }

        public long user_id { get; set; }

        public long primary_issue_id { get; set; }
    }
}