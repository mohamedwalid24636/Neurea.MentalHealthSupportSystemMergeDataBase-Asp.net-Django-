using Microsoft.AspNetCore.Mvc;
using Service.Abstraction;
using Shared.MedicineDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ApiMedicineController(IApiMedicineService _medicineService) : ControllerBase
    {

        // ================= GET ALL =================
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _medicineService.GetAllAsync();
            return Ok(result);
        }

        // ================= GET BY ID =================
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _medicineService.GetByIdAsync(id);

            if (result == null)
                return NotFound($"Medicine with id {id} not found");

            return Ok(result);
        }

        // ================= CREATE =================
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ApiMedicineCreateDto dto)
        {
            var result = await _medicineService.AddAsync(dto);

            if (result) return Ok("Medicine created successfully");
            else return BadRequest("Failed to create medicine");
               
        }

        // ================= UPDATE =================
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] ApiMedicineUpdateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _medicineService.UpdateAsync(dto);

            if (result) return Ok("Medicine updated successfully");
            else return BadRequest("There Are No Changes");
        }

        // ================= DELETE =================
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _medicineService.DeleteAsync(id);

            if (result == true)
            {

                return Ok("Medicine deleted successfully");
            }
            else if (result == false) return BadRequest("Failed to delete medicine");
            else return BadRequest($"medicine with id {id} is not found");
        }

        // ================= TOGGLE IS ACTIVE =================
        [HttpPatch("{id}/toggle-active")]
        public async Task<IActionResult> ToggleActive(int id, [FromQuery] bool isActive)
        {
            var result = await _medicineService.UpdateIsActiveAsync(id, isActive);
            if (result == false)
            {
                return Ok($"There Are No Changes 'You Sent the Same Data'");
            }
            else
            {
                return Ok("Status updated successfully");
            }
              
            
        }

    }
}
