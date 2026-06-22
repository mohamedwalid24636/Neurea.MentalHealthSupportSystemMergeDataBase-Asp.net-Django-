using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Shared
{
    public class ApiTherapistBokkingNotificationDto
    {
        public int alert_id { get; set; }

        public string message { get; set; }

        public string type { get; set; }

        public long user_id { get; set; }
     
        public string FullName { get; set; }

    }
}
