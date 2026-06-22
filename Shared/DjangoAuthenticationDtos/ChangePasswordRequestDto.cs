using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Shared.DjangoAuthenticationDtos
{
    public class ChangePasswordRequestDto
    {
        [JsonPropertyName("old_password")]
        public string OldPassword { get; set; }

        [JsonPropertyName("new_password")]
        public string NewPassword { get; set; }

        [JsonPropertyName("confirm_password")]
        public string ConfirmPassword { get; set; }
    }
}
