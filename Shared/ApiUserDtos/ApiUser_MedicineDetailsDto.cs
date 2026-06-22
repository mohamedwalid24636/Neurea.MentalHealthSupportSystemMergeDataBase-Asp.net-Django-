using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.ApiUserDtos
{
    public class ApiUser_MedicineDetailsDto
    {
        public long MedicineId { get; set; }

        public string Name { get; set; }

        public string Dosage { get; set; }

        public TimeOnly? ScheduledTime { get; set; }

        public DateOnly StartDate { get; set; }

        public DateOnly? EndDate { get; set; }

        public bool IsActive { get; set; }

        public string Notes { get; set; }

        // 👇 بيانات المريض
        public long PatientId { get; set; }

        public string PatientName { get; set; }

        public string PatientEmail { get; set; }
    }
}
