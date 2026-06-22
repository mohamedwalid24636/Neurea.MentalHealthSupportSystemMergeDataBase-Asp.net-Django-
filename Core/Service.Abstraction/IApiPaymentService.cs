using Shared.ApiPaymentDto;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.Abstraction
{
    public interface IApiPaymentService
    {
        Task<long> CreatePaymentAsync(ApiPaymentCreateDto dto);
        Task<bool> DeletePaymentAsync(long id);
        Task<IEnumerable<ApiPaymentDetailsDto>> GetAllPaymentsAsync();
        Task<ApiPaymentDetailsDto?> GetPaymentByIdAsync(long id);
        Task<long> UpdatePaymentAsync(ApiPaymentUpdateDto dto);
    }
}
