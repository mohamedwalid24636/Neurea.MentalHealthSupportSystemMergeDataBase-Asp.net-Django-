
using Shared.MedicineDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.Abstraction
{
    public interface IApiMedicineService
    {
        Task<List<ApiMedicineDetailsDto>> GetAllAsync();

        Task<ApiMedicineDetailsDto?> GetByIdAsync(int id);

        Task<bool> AddAsync(ApiMedicineCreateDto dto);

        Task<bool> UpdateAsync(ApiMedicineUpdateDto dto);

        Task<bool?> DeleteAsync(int id);

        Task<bool> UpdateIsActiveAsync(int id, bool isActive);
    }
}
