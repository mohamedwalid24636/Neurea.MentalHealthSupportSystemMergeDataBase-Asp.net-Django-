using AutoMapper;
using Domain.Models;
using Domain.RepositoriesAbstractions;
using Microsoft.Identity.Client;
using Service.Abstraction;
using Shared.MedicineDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service
{
    public class ApiMedicineService(IUnitOfWork _unitOfWork, IMapper _mapper) : IApiMedicineService
    {
        // ================= GET ALL =================
        public async Task<List<ApiMedicineDetailsDto>> GetAllAsync()
        {
            var medicines = await _unitOfWork.ApiMedicines.GetAllAsync();
            return _mapper.Map<List<ApiMedicineDetailsDto>>(medicines);
        }

        // ================= GET BY ID =================
        public async Task<ApiMedicineDetailsDto?> GetByIdAsync(int id)
        {
            var entity = await _unitOfWork.ApiMedicines.GetByIdAsync(id);
            return _mapper.Map<ApiMedicineDetailsDto>(entity);
        }

        // ================= ADD =================
        public async Task<bool> AddAsync(ApiMedicineCreateDto dto)
        {
            var entity = _mapper.Map<api_medicine>(dto);
            entity.created_at = DateTimeOffset.UtcNow;

            await _unitOfWork.ApiMedicines.AddAsync(entity);
            try {
                var result = await _unitOfWork.SaveChangesAsync();
                return result > 0;
            }
            catch (Exception ex)
            {
                // Handle the exception (e.g., log it)
                throw new Exception("An error occurred while adding the medicine.", ex);
            }
         
        }

        // ================= UPDATE =================
        public async Task<bool> UpdateAsync(ApiMedicineUpdateDto dto)
        {
            var entity = await _unitOfWork.ApiMedicines.GetByIdAsync(dto.id);

            if (entity == null) return false;
            _mapper.Map(dto, entity);

            _unitOfWork.ApiMedicines.Update(entity);
            try
            {
                var result = await _unitOfWork.SaveChangesAsync();
                return result > 0;
            }
            catch (Exception ex)
            {
                // Handle the exception (e.g., log it)
                throw new Exception("An error occurred while updating the medicine.", ex);

            }
        }

        // ================= DELETE =================
        public async Task<bool?> DeleteAsync(int id)
        {
            var entity = await _unitOfWork.ApiMedicines.GetByIdAsync(id);

            if (entity == null) return null;
            _unitOfWork.ApiMedicines.Delete(entity);
            try
            {
                var result = await _unitOfWork.SaveChangesAsync();
                return result > 0;
            }
            catch (Exception ex)
            {
                // Handle the exception (e.g., log it)
                throw new Exception("An error occurred while deleting the medicine.", ex);
            }
        }

        // ================= IS ACTIVE =================
        public async Task<bool> UpdateIsActiveAsync(int id, bool isActive)
        {
            var entity = await _unitOfWork.ApiMedicines.GetByIdAsync(id);

            if (entity == null) return false;
            entity.is_active = isActive;

            _unitOfWork.ApiMedicines.Update(entity);
            try
            {
                var result = await _unitOfWork.SaveChangesAsync();
                return result > 0 ;
            }
            catch (Exception ex)
            {
                // Handle the exception (e.g., log it)
                throw new Exception("An error occurred while updating the active status.", ex);
            }
        }
    }
}
