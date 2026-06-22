using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Shared.DjangoAuthenticationDtos
{
    public class ChangePasswordResponseDto
    {
        [JsonPropertyName("message")]
        public string Message { get; set; }

    }
}
