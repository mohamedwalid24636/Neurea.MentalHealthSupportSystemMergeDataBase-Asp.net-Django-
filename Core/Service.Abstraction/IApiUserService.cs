using Shared;
using Shared.ApiUserDtos;
using Shared.UserDto;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.Abstraction
{
    public interface IApiUserService
    {
        Task<IEnumerable<ApiUserDetailsDto>> GetAllAsync();
        Task<ApiUserDetailsDto?> GetByIdAsync(long id);
        public Task<IEnumerable<ApiTherapistPatientsDetalisDto>> GetPatientsByTherapistIdAsync(long therapistId);
        Task<IEnumerable<Api_Therapist_ReservedSessionsDto>> GetSessionsByTherapistAsync(long therapistId);
        public  Task<IEnumerable<ApiModLogDetailsDto>> GetMoodLogsByTherapistId(long therapistId);
        public Task<TherapistDashboardDto> GetTherapistDashboardAsync(long therapistId);
        public Task<TherapistPaymentsResponseDto> GetTherapistPaymentsAsync(long therapistId);
        public  Task<IEnumerable<ApiUser_MedicineDetailsDto>> GetMedicinesByTherapistAsync(long therapistId);
        public Task<IEnumerable<ApiTherapistBokkingNotificationDto>> GetTherapistBookingNotificationsAsync(long therapistId);
    }
}
