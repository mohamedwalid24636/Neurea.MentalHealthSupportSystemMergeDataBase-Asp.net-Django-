using Microsoft.AspNetCore.Mvc;
using Service.Abstraction;
using Shared.ApiReportDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ApiReportController(IApiReportService _reportService) : ControllerBase
    {


        // 🔹 Get All
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ApiReportDetailsDto>>> GetAllReports()
        {
            var reports = await _reportService.GetAllReportsAsync();
            return Ok(reports);
        }

        // 🔹 Get By Id
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiReportDetailsDto>> GetReportById(long id)
        {
            var report = await _reportService.GetReportByIdAsync(id);
            if (report == null)
                return NotFound();

            return Ok(report);
        }

        // 🔹 Create
        [HttpPost]
        public async Task<ActionResult> CreateReport(ApiReportCreateDto dto)
        {
            var result = await _reportService.CreateReportAsync(dto);
            if (result == 0)
                return BadRequest();

            return Ok(result);
        }

        // 🔹 Update
        [HttpPut]
        public async Task<ActionResult> UpdateReport(ApiReportUpdateDto dto)
        {
            var result = await _reportService.UpdateReportAsync(dto);
            if (result == 0)
                return NotFound();

            return Ok(result);
        }

        // 🔹 Delete
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteReport(long id)
        {
            var isDeleted = await _reportService.DeleteReportAsync(id);
            if (!isDeleted)
                return NotFound();

            return Ok();
        }







        [HttpGet("report-types")]
        public async Task<ActionResult<IEnumerable<ApiReportTypeDetailsDto>>> GetAllReportTypes()
        {
            var result = await _reportService.GetAllReportTypesAsync();

            return Ok(result);
        }

        [HttpPost("report-types")]
        public async Task<ActionResult> CreateReportType(ApiReportTypeCreateDto dto)
        {
            var result = await _reportService.CreateReportTypeAsync(dto);

            if (result == 0)
                return BadRequest();

            return Ok(result);
        }


        [HttpPost("contact-message")]
        public async Task<ActionResult> CreateContactMessage(ApiCreateContactMessageDto dto)
        {
            var result = await _reportService.CreateContactMessageAsync(dto);

            if (result == 0)
                return BadRequest();

            return Ok(result);
        }


        [HttpPost("contact-categories")]
        public async Task<ActionResult> CreateContactCategory(ApiCreateContactCategoryDto dto)
        {
            var result = await _reportService.CreateContactCategoryAsync(dto);

            if (result == 0)
                return BadRequest();

            return Ok(result);
        }
    }
}
