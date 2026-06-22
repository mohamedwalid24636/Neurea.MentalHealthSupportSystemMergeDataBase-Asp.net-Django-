using Domain.Models;
using Domain.RepositoriesAbstractions;
using Service.Abstraction;
using Shared.DjangoAuthenticationDtos;
using System;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace Service
{
    public class DjangoAuthService : IDjangoAuthService
    {
        private readonly HttpClient _http;
        private readonly IApiUserRepository _userRepository;

        public DjangoAuthService(HttpClient http, IApiUserRepository userRepository)
        {
            _http = http;
            _userRepository = userRepository;
        }

        // ================= REGISTER =================
        public async Task<(bool Success, string? Error, RegisterResponseDto? Data)> RegisterAsync(RegisterRequestDto request)
        {
            var json = JsonSerializer.Serialize(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _http.PostAsync("https://finaldjangotime-production.up.railway.app/api/register/", content);

            var responseText = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                return (false, responseText, null);

            var result = JsonSerializer.Deserialize<RegisterResponseDto>(responseText,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return (true, null, result);
        }

        // ================= REGISTER + ASSIGN ROLE =================
        public async Task<bool> RegisterAndAssignTherapistAsync(RegisterRequestDto request)
        {
            // 1️⃣ Register in Django
            var registerResult = await RegisterAsync(request);

            if (!registerResult.Success)
                throw new Exception(registerResult.Error);

            // 2️⃣ Get user by email (wait for sync)
            api_user? user = null;

            for (int i = 0; i < 3; i++)
            {
                user = await _userRepository.GetByEmailAsync(request.Email);
                if (user != null)
                    break;

                await Task.Delay(500);
            }

            if (user == null)
                throw new Exception("User not found after registration");

            // 3️⃣ Update role to therapist
            await _userRepository.UpdateRoleAsync(user.id, "therapist");

            return true;
        }

        // ================= LOGIN =================
        public async Task<(bool Success, string? Error, LoginResponseDto? Data)> LoginAsync(LoginRequestDto request)
        {
            var json = JsonSerializer.Serialize(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _http.PostAsync("https://finaldjangotime-production.up.railway.app/api/login/", content);

            var responseText = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                return (false, responseText, null);

            var result = JsonSerializer.Deserialize<LoginResponseDto>(responseText,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return (true, null, result);
        }

        // ================= CHANGE PASSWORD =================
        public async Task<(bool Success, string? Error, ChangePasswordResponseDto? Data)> ChangePasswordAsync(
            ChangePasswordRequestDto request,
            string token)
        {
            var json = JsonSerializer.Serialize(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            _http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            var response = await _http.PostAsync(
                "https://finaldjangotime-production.up.railway.app/api/change-password/",   
                content);

            var responseText = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                return (false, responseText, null);

            var result = JsonSerializer.Deserialize<ChangePasswordResponseDto>(
                responseText,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return (true, null, result);
        }

        // ================= FORGOT PASSWORD =================
        public async Task<(bool Success, string? Error, GenericMessageResponseDto? Data)> ForgotPasswordAsync(ForgotPasswordRequestDto request)
        {
            var json = JsonSerializer.Serialize(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _http.PostAsync(
                "https://finaldjangotime-production.up.railway.app/api/forgot-password/",
                content);

            var responseText = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                return (false, responseText, null);

            var result = JsonSerializer.Deserialize<GenericMessageResponseDto>(
                responseText,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return (true, null, result);
        }

        // ================= RESET PASSWORD =================
        public async Task<(bool Success, string? Error, GenericMessageResponseDto? Data)> ResetPasswordAsync(ResetPasswordRequestDto request)
        {
            var json = JsonSerializer.Serialize(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _http.PostAsync(
                "https://finaldjangotime-production.up.railway.app/api/reset-password/",
                content);

            var responseText = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                return (false, responseText, null);

            var result = JsonSerializer.Deserialize<GenericMessageResponseDto>(
                responseText,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return (true, null, result);
        }
    }
}