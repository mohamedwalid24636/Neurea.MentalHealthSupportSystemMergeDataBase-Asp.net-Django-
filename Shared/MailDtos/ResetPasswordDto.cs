using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Shared.MailDtos
{
    public class ResetPasswordDto
    {
        public string Token { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string NewPassword { get; set; } = default!;
        [Compare("NewPassword", ErrorMessage = "The new password and confirmation password do not match.")]
        public string ConfirmNewPassword { get; set; } = default!;
    }
}
