using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service.Abstraction;
using Shared.SsseionDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Presentation.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class ApiSessionController(IApiSessionService _sessionService) : ControllerBase
    {
        // 🔹 Get All
        //[Authorize]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ApiSessionDetailsDto>>> GetAllSessions()
        {
            var userId = User.FindFirst("user_id")?.Value;
            var sessions = await _sessionService.GetAllSessionsAsync();

            return Ok(sessions);
        }

        // 🔹 Get By Id
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiSessionDetailsDto>> GetSessionById(int id)
        {
            var session = await _sessionService.GetSessionByIdAsync(id);

            if (session == null)
                return NotFound();

            return Ok(session);
        }

        // 🔹 Create
        [HttpPost]
        public async Task<ActionResult> CreateSession(CreateApiSessionDto createSessionDto)
        {
            var result = await _sessionService.CreateSessionAsync(createSessionDto);

            if (result == 0)
                return BadRequest();

            return Ok(result);
        }

        // 🔹 Update
        [HttpPut]
        public async Task<ActionResult> UpdateSession(UpdateApiSessionDto updateSessionDto)
        {
            var result = await _sessionService.UpdateSessionAsync(updateSessionDto);

            if (result == 0)
                return NotFound();

            return Ok(result);
        }

        // 🔹 Delete
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteSession(int id)
        {
            var isDeleted = await _sessionService.DeleteSessionAsync(id);

            if (!isDeleted)
                return NotFound();

            return Ok();
        }

        [HttpPatch("change-attendance")]
        public async Task<ActionResult> ChangeAttendance(ChangeAttendanceDto dto)
        {
            var result = await _sessionService
                .ChangeAttendanceAsync(dto.SessionId, dto.Attendance);

            if (!result)
                return NotFound();

            return Ok();
        }

        [HttpPatch("change-status")]
        public async Task<ActionResult> ChangeStatus(ChangeSessionStatusDto dto)
        {
            var result = await _sessionService
                .ChangeSessionStatusAsync(dto.SessionId, dto.Status);

            if (!result)
                return NotFound();

            return Ok();
        }

        [HttpPatch("changeSessionreport")]
        public async Task<ActionResult> ChangeReport(ChangeSessionReportDto dto)
        {
            var result = await _sessionService
                .ChangeSessionReportAsync(dto.SessionId, dto.Report);

            if (!result)
                return NotFound();

            return Ok();
        }
    }

}
