using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service.Abstraction;
using Shared;
using Shared.ApiAlertDtos;
using Shared.ApiReportDtos;
using Shared.ApiUserDtos;
using Shared.UserDto;

namespace Presentation.Controllers
{
    //[Authorize(Policy = "Admin")]
    [ApiController]
    [Route("api/[controller]")]
    public class ApiAdminsController(IApiAdminService _adminService) : ControllerBase
    {
        // 🔹 Get All Users
        [HttpGet("GetAllusers")]
        public async Task<ActionResult<IEnumerable<ApiUserDetailsDto?>>> GetAllUsers()
        {
            var users = await _adminService.GetAllUsersAsync();
            return Ok(users);
        }

        // 🔹 Get All Therapists
        [HttpGet("GetAllTherapists")]
        public async Task<ActionResult<IEnumerable<ApiTherapistDetailsDto?>>> GetAllTherapists()
        {
            var therapists = await _adminService.GetAllTherapistsAsync();
            return Ok(therapists);
        }

        // 🔹 Get User By Id
        [HttpGet("GetUserOrTherapistById/{id}")]
        public async Task<ActionResult<ApiUserDetailsDto?>> GetUserById(long id)
        {
            var user = await _adminService.GetByIdAsync(id);

            if (user == null)
                return NotFound($"User with id {id} not found");

            return Ok(user);
        }

        // 🔹 Activate / Deactivate User
        [HttpPut("activateAccount")]
        public async Task<ActionResult> ActivateUser(ApiActivateAccountDto apiActivateAccountDto)
        {
            var result = await _adminService.ActivateUser(apiActivateAccountDto);
            if (result)
                return Ok("User activation status updated successfully");
            return BadRequest("There are No New Changes");
        }


        [HttpPut("UpdateAccountRole")]
        public async Task<ActionResult> UpdateAccountRole(ApiUpdateAccountRoleDto dto)
        {
            var result = await _adminService.UpdateAccountRole(dto);

            if (result)
                return Ok("User role updated successfully");

            return BadRequest("No changes were made");
        }



        // 🔹 Get All Contact Messages
        [HttpGet("GetAllContactMessages")]
        public async Task<ActionResult<IEnumerable<ApiContactMessageDetailsDto?>>> GetAllContactMessages()
        {
            var messages = await _adminService.GetAllContactMessageAsync();
            return Ok(messages);
        }

        // 🔹 Get Contact Message By Id
        [HttpGet("GetContactMessageById/{id}")]
        public async Task<ActionResult<ApiContactMessageDetailsDto?>> GetContactMessageById(long id)
        {
            var message = await _adminService.GetContactMessageByIdAsync(id);

            if (message == null)
                return NotFound($"Contact message with id {id} not found");

            return Ok(message);
        }


        // 🔹 Get All Reports
        [HttpGet("GetAllreports")]
        public async Task<ActionResult<IEnumerable<ApiReportDetailsDto?>>> GetAllReports()
        {
            var reports = await _adminService.GetAllReportsAsync();
            return Ok(reports);
        }

        // 🔹 Get Report By Id
        [HttpGet("GetReportById/{id}")]
        public async Task<ActionResult<ApiReportDetailsDto?>> GetReportById(long id)
        {
            var report = await _adminService.GetReportByIdAsync(id);

            if (report == null)
                return NotFound($"Report with id {id} not found");

            return Ok(report);
        }

        // 🔹 Get All Registration Alerts
        [HttpGet("GetAllRegistrationAlerts")]
        public async Task<ActionResult<IEnumerable<ApiAlertDetailsDto?>>> GetAllRegistrationAlerts()
        {
            var alerts = await _adminService.GetAllRegistrationAlertsAsync();
            return Ok(alerts);
        }


    }
}