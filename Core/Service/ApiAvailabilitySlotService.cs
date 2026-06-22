using AutoMapper;
using Domain.Exceptions;
using Domain.Models;
using Domain.RepositoriesAbstractions;
using Service.Abstraction;
using Shared.api_AvailabiltySlotDtsos;
using Shared.AvailabiltySlotDtsos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service
{
    public class ApiAvailabilitySlotService(IUnitOfWork _unitOfWork, IMapper _mapper) : IApiAvailabilitySlotService
    {

        public async Task<IEnumerable<Api_AvailabilitySlotDetailsDto>> GetAllAsync()
        {
            var data = await _unitOfWork.ApiAvailabilitySlots.GetAllAsync();
            return _mapper.Map<IEnumerable<Api_AvailabilitySlotDetailsDto>>(data);
        }

        public async Task<Api_AvailabilitySlotDetailsDto?> GetByIdAsync(long id)
        {
            var entity = await _unitOfWork.ApiAvailabilitySlots.GetByIdAsync(id);
            if (entity == null) throw new AvailabilitySlotNotFoundException(id);

            return _mapper.Map<Api_AvailabilitySlotDetailsDto>(entity);
        }

        public async Task<long> CreateAsync(Api_AvailabilitySlotCreateDto dto)
        {
            var entity = _mapper.Map<api_availabilityslot>(dto);

            await _unitOfWork.ApiAvailabilitySlots.AddAsync(entity);
            try
            {
                var r = await _unitOfWork.SaveChangesAsync();
                if (r > 0)
                {
                    return entity.id;
                }
                throw new Exception("Failed to create the availability slot.");
            }
            catch (Exception ex)
            {
                // Log the exception (ex) here if you have a logging mechanism
                throw new Exception("An error occurred while creating the availability slot.", ex);
            }
        }
        public async Task<IEnumerable<long>> CreateRangeAsync(IEnumerable<Api_AvailabilitySlotCreateDto> dtos)
        {
            var entities = _mapper.Map<IEnumerable<api_availabilityslot>>(dtos);

            await _unitOfWork.ApiAvailabilitySlots.AddRangeAsync(entities);
            var result = await _unitOfWork.SaveChangesAsync();

            if (result > 0)
            {
                return entities.Select(x => x.id).ToList();
            }

            throw new Exception("Failed to create the availability slots.");
        }
        public async Task<bool> UpdateAsync(Api_AvailabilitySlotUpdateDto dto)
        {
            var existing = await _unitOfWork.ApiAvailabilitySlots.GetByIdAsync(dto.id);
            if (existing == null) throw new AvailabilitySlotNotFoundException(dto.id);

            _mapper.Map(dto, existing);

            _unitOfWork.ApiAvailabilitySlots.Update(existing);
            try
            {
                var result = await _unitOfWork.SaveChangesAsync();
                if (result > 0)
                {
                    return true;
                }
                throw new Exception("No New Changes to update the availability slot.");
            }
            catch (Exception ex)
            {
                // Log the exception (ex) here if you have a logging mechanism
                throw new Exception("An error occurred while updating the availability slot.", ex);

            }
        }
        public async Task<bool> DeleteAsync(long id)
        {
            var entity = await _unitOfWork.ApiAvailabilitySlots.GetByIdAsync(id);
            if (entity == null) throw new AvailabilitySlotNotFoundException(id);

            _unitOfWork.ApiAvailabilitySlots.Delete(entity);
            try
            {
                var result = await _unitOfWork.SaveChangesAsync();
                if (result > 0)
                {
                    return true;
                }
                throw new Exception("Failed to delete the availability slot With ID: " + id);
            }
            catch (Exception ex)
            {
                // Log the exception (ex) here if you have a logging mechanism
                throw new Exception("An error occurred while deleting the availability slot.", ex);
            }

           
        }



        public async Task<IEnumerable<ApiTherapistAvailabilitySlotsDetalisDto>> GetSlotsByTherapistIdAsync(long therapistId)
        {
            var slots = await _unitOfWork.ApiAvailabilitySlots
                .GetAllAvailabilitySlotsByTherapistIdAsync(therapistId);

            return slots.Select(x => new ApiTherapistAvailabilitySlotsDetalisDto
            {
                Id = x.id,
                Date = x.date,
                StartTime = x.start_time,
                IsBooked = x.is_booked,

                TherapistId = x.therapist_id,
                TherapistName = x.therapist?.user != null
                    ? x.therapist.user.first_name + " " + x.therapist.user.last_name
                    : null,

                PatientId = x.patient_id,
                PatientName = x.patient != null
                    ? x.patient.first_name + " " + x.patient.last_name
                    : null
            }).ToList();

        }

    }
}
