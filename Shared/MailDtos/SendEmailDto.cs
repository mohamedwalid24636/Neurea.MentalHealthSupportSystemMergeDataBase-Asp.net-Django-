using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.MailDtos
{
    public class SendEmailDto
    {
        public string To { get; set; } = default!;
        public string Subject { get; set; } = default!;
        public string Body { get; set; } = default!;
    }
}
