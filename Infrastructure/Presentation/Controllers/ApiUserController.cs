using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service.Abstraction;
using Shared.ApiUserDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Presentation.Controllers
{


    //[Authorize(Policy = "Therapist")]
    [ApiController]
    [Route("api/users")]
    public class UsersController : ControllerBase
    {
        private readonly IApiUserService _userService;

        public UsersController(IApiUserService userService)
        {
            _userService = userService;
        }

        // GET: api/users
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _userService.GetAllAsync();

            return Ok(users);
        }

        // GET: api/users/{id}
        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetById(long id)
        {
            var user = await _userService.GetByIdAsync(id);

            if (user == null)
                return NotFound(new { message = "User not found" });

            return Ok(user);
        }

        [HttpGet("therapist/{therapistId}/patients")]
        public async Task<ActionResult<IEnumerable<ApiTherapistPatientsDetalisDto>>> GetPatientsByTherapist(long therapistId)
        {
            var patients = await _userService.GetPatientsByTherapistIdAsync(therapistId);
            return Ok(patients);
        }
        
        [HttpGet("therapist/{therapistId}/sessions")]
        public async Task<ActionResult<IEnumerable<Api_Therapist_ReservedSessionsDto>>> GetSessionsByTherapist(long therapistId)
        {
            var sessions = await _userService.GetSessionsByTherapistAsync(therapistId);
            return Ok(sessions);
        }

        [HttpGet("therapist/{therapistId}/moodlogs")]
        public async Task<IActionResult> GetMoodLogsByTherapist(long therapistId)
        {
            var result = await _userService.GetMoodLogsByTherapistId(therapistId);

            if (result == null || !result.Any())
                return NotFound("No mood logs found for this therapist.");

            return Ok(result);
        }


        [HttpGet("therapist/{therapistId}/dashboard")]
        public async Task<IActionResult> GetDashboard(long therapistId)
        {
            var result = await _userService.GetTherapistDashboardAsync(therapistId);

            if (result == null)
                return NotFound("Therapist dashboard not found");

            return Ok(result);
        }

        [HttpGet("therapist/{therapistId}/payments")]
        public async Task<IActionResult> GetTherapistPayments(long therapistId)
        {
            var result = await _userService.GetTherapistPaymentsAsync(therapistId);

            if (result == null)
                return NotFound("Therapist not found");

            return Ok(result);
        }



        [HttpGet("therapist/{therapistId}/TherapistBookingNotifications")]
        public async Task<IActionResult>
        GetTherapistBookingNotifications(long therapistId)
            {
                var result = await _userService
                    .GetTherapistBookingNotificationsAsync(therapistId);

                if (result == null || !result.Any())
                    return NotFound("No booking notifications found");

                return Ok(result);
            }





        [HttpGet("therapist/{therapistId}/medicines")]
        public async Task<ActionResult<IEnumerable<ApiUser_MedicineDetailsDto>>> GetMedicinesByTherapist(long therapistId)
        {
            if (therapistId <= 0)
                return BadRequest("Invalid therapist ID");

            try
            {
                var result = await _userService.GetMedicinesByTherapistAsync(therapistId);

                if (result == null || !result.Any())
                    return NotFound("No medicines found for this therapist");

                return Ok(result);
            }
            catch (Exception ex)
            {
                // يفضل تستخدم Logging بدل كده
                return StatusCode(500, "An error occurred while processing your request");
            }
        }
    }
}

