using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Shared.DjangoAuthenticationDtos
{
    public class ResetPasswordRequestDto
    {
        [JsonPropertyName("code")]
        public string Code { get; set; }

        [JsonPropertyName("new_password")]
        public string NewPassword { get; set; }

        [JsonPropertyName("confirm_password")]
        public string ConfirmPassword { get; set; }
    }
}
