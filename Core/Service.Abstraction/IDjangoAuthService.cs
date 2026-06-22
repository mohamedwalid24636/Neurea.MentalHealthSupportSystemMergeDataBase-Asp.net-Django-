using Shared.DjangoAuthenticationDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.Abstraction
{
    public interface IDjangoAuthService
    {
        //public Task<RegisterResponseDto?> RegisterAsync(RegisterRequestDto request);
        public Task<(bool Success, string? Error, RegisterResponseDto? Data)> RegisterAsync(RegisterRequestDto request);

        public Task<(bool Success, string? Error, LoginResponseDto? Data)> LoginAsync(LoginRequestDto request);
        public Task<(bool Success, string? Error, ChangePasswordResponseDto? Data)> ChangePasswordAsync( ChangePasswordRequestDto request,  string token);
        Task<(bool Success, string? Error, GenericMessageResponseDto? Data)> ForgotPasswordAsync(ForgotPasswordRequestDto request);

        Task<(bool Success, string? Error, GenericMessageResponseDto? Data)> ResetPasswordAsync(ResetPasswordRequestDto request);
        public  Task<bool> RegisterAndAssignTherapistAsync(RegisterRequestDto request);
    }

}

