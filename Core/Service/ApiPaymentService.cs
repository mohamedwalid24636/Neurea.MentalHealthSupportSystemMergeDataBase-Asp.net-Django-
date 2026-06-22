using AutoMapper;
using Domain.Models;
using Domain.RepositoriesAbstractions;
using Service.Abstraction;
using Shared.ApiPaymentDto;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service
{
    public class ApiPaymentService(IUnitOfWork _unitOfWork, IMapper _mapper) : IApiPaymentService
    {
        // CREATE
        public async Task<long> CreatePaymentAsync(ApiPaymentCreateDto dto)
        {
            var entity = _mapper.Map<api_payment>(dto);
            entity.created_at = DateTimeOffset.UtcNow;

            await _unitOfWork.ApiPayments.AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();

            return entity.id;
        }

        // DELETE
        public async Task<bool> DeletePaymentAsync(long id)
        {
            var entity = await _unitOfWork.ApiPayments.GetByIdAsync(id);
            if (entity == null) return false;

            _unitOfWork.ApiPayments.Delete(entity);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        // GET ALL
        public async Task<IEnumerable<ApiPaymentDetailsDto>> GetAllPaymentsAsync()
        {
            var data = await _unitOfWork.ApiPayments.GetAllAsync();
            return _mapper.Map<IEnumerable<ApiPaymentDetailsDto>>(data);
        }

        // GET BY ID
        public async Task<ApiPaymentDetailsDto?> GetPaymentByIdAsync(long id)
        {
            var entity = await _unitOfWork.ApiPayments.GetByIdAsync(id);
            if (entity == null) return null;

            return _mapper.Map<ApiPaymentDetailsDto>(entity);
        }

        // UPDATE
        public async Task<long> UpdatePaymentAsync(ApiPaymentUpdateDto dto)
        {
            var entity = await _unitOfWork.ApiPayments.GetByIdAsync(dto.id);
            if (entity == null) return 0;

            _mapper.Map(dto, entity);

            _unitOfWork.ApiPayments.Update(entity);
            await _unitOfWork.SaveChangesAsync();

            return entity.id;
        }
    }
}
