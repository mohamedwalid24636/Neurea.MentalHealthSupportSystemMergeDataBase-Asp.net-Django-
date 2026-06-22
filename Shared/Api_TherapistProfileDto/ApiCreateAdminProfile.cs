using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Shared.Api_TherapistProfileDto
{
    public class ApiCreateAdminProfile
    {
      
        public IFormFile? Image { get; set; }

        public long user_id { get; set; }

    }
}
