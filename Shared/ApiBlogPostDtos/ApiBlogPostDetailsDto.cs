using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Shared.ApiBlogPostDtos
{
    public class ApiBlogPostDetailsDto
    {
        public int blog_id { get; set; }

        [Required]
        [StringLength(255)]
        public string title { get; set; }

        [Required]
        public string content { get; set; }

        public DateTimeOffset publish_date { get; set; }

        [Required]
        [StringLength(50)]
        public string category { get; set; }

        [StringLength(100)]
        public string featured_image { get; set; }

        public long? author_id { get; set; }
    }
}
