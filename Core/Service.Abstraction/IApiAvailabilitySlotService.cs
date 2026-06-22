using Shared.api_AvailabiltySlotDtsos;
using Shared.AvailabiltySlotDtsos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.Abstraction
{
    public interface IApiAvailabilitySlotService
    {
        Task<IEnumerable<Api_AvailabilitySlotDetailsDto>> GetAllAsync();
        Task<Api_AvailabilitySlotDetailsDto?> GetByIdAsync(long id);
        Task<long> CreateAsync(Api_AvailabilitySlotCreateDto dto);
        Task<IEnumerable<long>> CreateRangeAsync(IEnumerable<Api_AvailabilitySlotCreateDto> dtos);
        Task<bool> UpdateAsync(Api_AvailabilitySlotUpdateDto dto);
        Task<bool> DeleteAsync(long id);
        public Task<IEnumerable<ApiTherapistAvailabilitySlotsDetalisDto>> GetSlotsByTherapistIdAsync(long therapistId);
    }
}

