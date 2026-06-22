using Microsoft.AspNetCore.Mvc;
using Service.Abstraction;
using Shared.AvailabiltySlotDtsos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ApiAvailabilitySlotsController(IApiAvailabilitySlotService _ApiAvailabilitySlotService) : ControllerBase
    {
        // GET: api/ApiAvailabilitySlots
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _ApiAvailabilitySlotService.GetAllAsync();
            return Ok(result);
        }

        // GET: api/ApiAvailabilitySlots/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(long id)
        {
            var result = await _ApiAvailabilitySlotService.GetByIdAsync(id);

            return Ok(result);
        }

        // POST: api/ApiAvailabilitySlots
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Api_AvailabilitySlotCreateDto dto)
        {

            var id = await _ApiAvailabilitySlotService.CreateAsync(dto);

            return CreatedAtAction(nameof(GetById), new { id }, new { id });
        }

        [HttpPost("bulk")]
        public async Task<IActionResult> CreateRange([FromBody] IEnumerable<Api_AvailabilitySlotCreateDto> dtos)
        {

            var ids = await _ApiAvailabilitySlotService.CreateRangeAsync(dtos);

            return Ok(new
            {
                ids,
                count = ids.Count()
            });
        }

        // PUT: api/ApiAvailabilitySlots
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] Api_AvailabilitySlotUpdateDto dto)
        {
            var result = await _ApiAvailabilitySlotService.UpdateAsync(dto);
            return Ok("Updated successfully");
        }

        // DELETE: api/ApiAvailabilitySlots/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            var result = await _ApiAvailabilitySlotService.DeleteAsync(id);

            return Ok($"Slot with id {id} Deleted successfully");
        }


        [HttpGet("therapist/{therapistId}/slots")]
        public async Task<IActionResult> GetSlotsByTherapistId(long therapistId)
        {
            var result = await _ApiAvailabilitySlotService.GetSlotsByTherapistIdAsync(therapistId);

            if (result == null || !result.Any())
                return NotFound("No availability slots found for this therapist");

            return Ok(result);
        }
    }
}
