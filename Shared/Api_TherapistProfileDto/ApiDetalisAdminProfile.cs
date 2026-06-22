using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Shared.Api_TherapistProfileDto
{
    public class ApiDetalisAdminProfile
    {

        public long user_id { get; set; }

        public string username { get; set; }


        public string first_name { get; set; }


        public string last_name { get; set; }

        public string mobile_phone { get; set; }






        public long adminProfile_id { get; set; }

        public string? PictureUrlConfirm { get; set; }
        public string? PictureName { get; set; }

    }
}
