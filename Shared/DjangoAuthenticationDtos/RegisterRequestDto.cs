using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Shared.DjangoAuthenticationDtos
{
    public class RegisterRequestDto
    {
        [JsonPropertyName("first_name")]
        public string FirstName { get; set; }

        [JsonPropertyName("last_name")]
        public string LastName { get; set; }

        [JsonPropertyName("email")]
        public string Email { get; set; }

        [JsonPropertyName("password")]
        public string Password { get; set; }

        [JsonPropertyName("password2")]
        public string Password2 { get; set; }

        [JsonPropertyName("gender")]
        public string Gender { get; set; }

        [JsonPropertyName("mobile_phone")]
        public string MobilePhone { get; set; }

      
        [JsonPropertyName("emergency_contact_phone")]
        public string EmergencyContactPhone { get; set; }
    }
}
