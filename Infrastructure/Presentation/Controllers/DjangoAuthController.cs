using Microsoft.AspNetCore.Mvc;
using Service.Abstraction;
using Shared.DjangoAuthenticationDtos;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using static System.Net.WebRequestMethods;

namespace Presentation.Controllers
{

    [ApiController]
    [Route("api/auth")]
    public class DjangoAuthController(IDjangoAuthService _djangoAuthService) : ControllerBase
    {

        // ================= REGISTER =================
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto request)
        {
            var result = await _djangoAuthService.RegisterAsync(request);

            if (!result.Success)
            {
                return BadRequest(new
                {
                    message = "Validation Error",
                    details = result.Error
                });
            }

            return Ok(result.Data);
        }


        // ================= REGISTER + ASSIGN THERAPIST =================
        [HttpPost("register-therapist")]
        public async Task<IActionResult> RegisterAndAssignTherapist([FromBody] RegisterRequestDto request)
        {
            try
            {
                var result = await _djangoAuthService.RegisterAndAssignTherapistAsync(request);

                if (!result)
                {
                    return BadRequest(new
                    {
                        message = "Failed to register and assign therapist"
                    });
                }

                return Ok(new
                {
                    message = "User registered and assigned as therapist successfully"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = "Error occurred",
                    details = ex.Message
                });
            }
        }






        // ================= LOGIN =================
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
        {
            var result = await _djangoAuthService.LoginAsync(request);

            if (!result.Success)
            {
                return Unauthorized(new
                {
                    message = "Login Failed",
                    details = result.Error
                });
            }

            return Ok(result.Data);
        }


        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequestDto request)
        {
            var token = Request.Headers.Authorization.ToString().Replace("Bearer ", "");

            var result = await _djangoAuthService.ChangePasswordAsync(request, token);

            if (!result.Success)
            {
                return BadRequest(new
                {
                    message = "Change Password Failed",
                    details = result.Error
                });
            }

            return Ok(result.Data);
        }



        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequestDto request)
        {
            var result = await _djangoAuthService.ForgotPasswordAsync(request);

            if (!result.Success)
            {
                return BadRequest(new
                {
                    message = "Forgot Password Failed",
                    details = result.Error
                });
            }

            return Ok(result.Data);
        }



        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequestDto request)
        {
            var result = await _djangoAuthService.ResetPasswordAsync(request);

            if (!result.Success)
            {
                return BadRequest(new
                {
                    message = "Reset Password Failed",
                    details = result.Error
                });
            }

            return Ok(result.Data);
        }


    }
}
