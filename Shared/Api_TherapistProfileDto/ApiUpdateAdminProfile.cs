using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Shared.Api_TherapistProfileDto
{
    public class ApiUpdateAdminProfile
    {
        public long user_id { get; set; }



        public string first_name { get; set; }


        public string last_name { get; set; }

        public string mobile_phone { get; set; }






        public long adminProfile_id { get; set; }

        public string? PictureName { get; set; }

        public IFormFile? Image { get; set; }

        public long user_id_Fk { get; set; }
    }
}
