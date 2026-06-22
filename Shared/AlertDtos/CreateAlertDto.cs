using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.AlertDtos
{
    public class CreateAlertDto
    {
        public string Message { get; set; }    // نص التنبيه
        public string Type { get; set; }       // نوع التنبيه (مثلاً: Warning, Info, Error)


        public int UserId { get; set; }

    }
}
