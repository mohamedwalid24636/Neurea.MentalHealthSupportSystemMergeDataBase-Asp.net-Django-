using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Shared.MedicineDtos
{
    public class ApiMedicineDetailsDto
    {
        
        public long id { get; set; }

        [Required]
        [StringLength(255)]
        public string name { get; set; }

        [Required]
        [StringLength(100)]
        public string dosage { get; set; }

        [Required]
        [StringLength(100)]
        public string frequency { get; set; }

        public TimeOnly? scheduled_time { get; set; }

        public DateOnly start_date { get; set; }

        public DateOnly? end_date { get; set; }

        public bool is_active { get; set; }

        [Required]
        public string instructions { get; set; }

        [Required]
        public string notes { get; set; }

        public DateTimeOffset created_at { get; set; }

        public DateTimeOffset updated_at { get; set; }

        public long patient_id { get; set; }

        public long prescribed_by_id { get; set; }
    }
}
