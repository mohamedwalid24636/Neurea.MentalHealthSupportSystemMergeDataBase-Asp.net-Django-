using Microsoft.AspNetCore.Mvc;
using Service.Abstraction;
using Shared.ApiPaymentDto;
using System;
using System.Collections.Generic;
using System.Text;

namespace Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ApiPaymentController(IApiPaymentService _paymentService) : Controller
    {
        // 🔹 Get All
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ApiPaymentDetailsDto>>> GetAllPayments()
        {
            var payments = await _paymentService.GetAllPaymentsAsync();
            return Ok(payments);
        }

        // 🔹 Get By Id
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiPaymentDetailsDto>> GetPaymentById(long id)
        {
            var payment = await _paymentService.GetPaymentByIdAsync(id);
            if (payment == null)
                return NotFound();

            return Ok(payment);
        }

        // 🔹 Create
        [HttpPost]
        public async Task<ActionResult> CreatePayment(ApiPaymentCreateDto dto)
        {
            var result = await _paymentService.CreatePaymentAsync(dto);
            if (result == 0)
                return BadRequest();

            return Ok(result);
        }

        // 🔹 Update
        [HttpPut]
        public async Task<ActionResult> UpdatePayment(ApiPaymentUpdateDto dto)
        {
            var result = await _paymentService.UpdatePaymentAsync(dto);
            if (result == 0)
                return NotFound();

            return Ok(result);
        }

        // 🔹 Delete
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeletePayment(long id)
        {
            var isDeleted = await _paymentService.DeletePaymentAsync(id);
            if (!isDeleted)
                return NotFound();

            return Ok();
        }
    }
}
