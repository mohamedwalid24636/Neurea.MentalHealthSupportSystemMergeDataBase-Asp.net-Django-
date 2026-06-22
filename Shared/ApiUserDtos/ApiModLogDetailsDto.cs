using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.ApiUserDtos
{
    public class ApiModLogDetailsDto
    {
        public string MoodType { get; set; }
        public short MoodValue { get; set; }
        public string Note { get; set; }
        public DateTimeOffset CreatedAt { get; set; }

        public long UserId { get; set; }
        public string UserName { get; set; }
    }
}
