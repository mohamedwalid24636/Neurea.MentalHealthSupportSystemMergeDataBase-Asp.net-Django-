using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Shared.ApiPaymentDto
{
    public class ApiPaymentDetailsDto
    {
        public long id { get; set; }

        [Column(TypeName = "numeric(10, 2)")]
        public decimal amount { get; set; }

        [Required]
        [StringLength(100)]
        public string transaction_id { get; set; }

        [Required]
        [StringLength(20)]
        public string status { get; set; }

        public DateTimeOffset created_at { get; set; }

        public long patient_id { get; set; }

        public long? slot_id { get; set; }

        public long therapist_id { get; set; }
    }
}
