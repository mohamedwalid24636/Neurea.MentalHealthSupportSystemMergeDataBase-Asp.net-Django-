using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Shared.ApiReportDtos
{
    public class ApiCreateContactCategoryDto
    {

        [Required]
        [StringLength(100)]
        public string name { get; set; }

        [Required]
        [StringLength(100)]
        public string code { get; set; }
    }
}
