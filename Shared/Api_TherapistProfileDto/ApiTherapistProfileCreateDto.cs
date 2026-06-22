using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Shared.Api_TherapistProfileDto
{
    public class ApiTherapistProfileCreateDto
    {


     
        [StringLength(255)]
        public string specialization { get; set; }

        [StringLength(255)]
        public string location { get; set; }

    
        public string bio_summary { get; set; }

        public int years_of_experience { get; set; }

        public int patients_count { get; set; }

        [Column(TypeName = "numeric(10, 2)")]
        public decimal hourly_rate { get; set; }

        public double avg_rating { get; set; }

        public int review_count { get; set; }



        public IFormFile? Image { get; set; }

        public long user_id { get; set; }

    }
}
