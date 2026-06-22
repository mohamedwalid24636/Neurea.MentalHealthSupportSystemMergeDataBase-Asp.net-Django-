using Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.RepositoriesAbstractions
{
    public interface IApiUserRepository
    {
        Task<IEnumerable<api_user>> GetAllAsync();
        Task<api_user?> GetByIdAsync(long id);
        public Task<IEnumerable<api_user>> GetPatientsByTherapistIdAsync(long therapistId);
        public Task<IEnumerable<api_session>> GetSessionsByTherapistIdAsync(long therapistId);
        public Task<IEnumerable<api_moodlog>> GetMoodLogsByTherapistId(long therapistId);
        public Task<int> GetPatientsCountByTherapistIdAsync(long therapistId);
        public Task<decimal> GetTherapistTotalEarningsAsync(long therapistId);
        public Task<int> GetCompletedSessionsCountAsync(long therapistId);
        public Task<IEnumerable<api_payment>> GetTherapistPaymentsAsync(long therapistId);
        public Task<IEnumerable<api_medicine>> GetMedicinesByTherapistIdAsync(long therapistId);


        public  Task<api_user?> GetByEmailAsync(string email);
        public  Task<bool> UpdateRoleAsync(long userId, string role);
        Task<IEnumerable<api_alert>> GetTherapistBookingNotificationsAsync(long therapistId);
    }
}
