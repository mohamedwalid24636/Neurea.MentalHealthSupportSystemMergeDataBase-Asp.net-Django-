using Microsoft.AspNetCore.Mvc;
using Service.Abstraction;
using Shared.Api_TherapistProfileDto;
using System;
using System.Collections.Generic;
using System.Text;

namespace Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ApiTherapistProfileController(IApiTherapistProfileService _service) : ControllerBase
    {

        [HttpGet("ProfileId/{id}")]
        public async Task<ActionResult<ApiTherapistProfileDetailsDto>> GetById(long id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpGet("GetByTherapistId/{userId}")]
        public async Task<ActionResult<ApiTherapistProfileDetailsDto>> GetByUserId(long userId)
        {
            var result = await _service.GetProfileByUserIdAsync(userId);

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpGet("GetAll")]
        public async Task<ActionResult<IEnumerable<ApiTherapistProfileDetailsDto>>> GetAll()
        {
            var result = await _service.GetAllAsync();
            return Ok(result);
        }

        [HttpPost("Create")]
        public async Task<ActionResult<ApiTherapistProfileDetailsDto>> Create(ApiTherapistProfileCreateDto dto)
        {
            var result = await _service.CreateAsync(dto);
            return Ok(result);
        }

        [HttpPut("Update")]
        public async Task<ActionResult<ApiTherapistProfileDetailsDto>> Update(ApiTherapistProfileUpdateDto dto)
        {
            var result = await _service.UpdateAsync(dto);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpDelete("Delete/ProfileId/{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            var success = await _service.DeleteAsync(id);

            if (!success)
            {
                return NotFound(new
                {
                    success = false,
                    message = "Item not found."
                });
            }

            return Ok(new
            {
                success = true,
                message = "Item deleted successfully."
            });
        }








        [HttpPut("UpdateAdminProfile")]
        public async Task<ActionResult<ApiDetalisAdminProfile>>
            UpdateAdminProfile([FromForm] ApiUpdateAdminProfile dto)
        {
            var result = await _service
                .UpdateAdminProfileAsync(dto);

            if (result == null)
                return NotFound();

            return Ok(result);
        }




        [HttpGet("GetAdminProfileByUserId/{userId}")]
        public async Task<ActionResult<ApiDetalisAdminProfile>>
            GetAdminProfileByUserId(long userId)
        {
            var result = await _service
                .GetAdminProfileByUserIdAsync(userId);

            if (result == null)
                return NotFound();

            return Ok(result);
        }



        [HttpPost("CreateAdminProfile")]
        public async Task<ActionResult<ApiDetalisAdminProfile>>
            CreateAdminProfile([FromForm] ApiCreateAdminProfile dto)
        {
            var result = await _service.CreateAdminProfileAsync(dto);

            return Ok(result);
        }






    }


}
