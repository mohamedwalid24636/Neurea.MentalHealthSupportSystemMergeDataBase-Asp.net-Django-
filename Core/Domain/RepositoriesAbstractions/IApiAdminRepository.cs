using Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.RepositoriesAbstractions
{
    public interface IApiAdminRepository
    {
        public  Task ActivateUser(long id, bool Active);
        public  Task<IEnumerable<api_user>> GetAlltherapistsAsync();
        public  Task<IEnumerable<api_user>> GetAllUsersAsync();
        public  Task<api_user?> GetByIdAsync(long id);
        public Task UpdateAccountRole(long id, string role);



        public Task<IEnumerable<api_contactmessage>> GetAllContactMessageAsync();
        public Task<api_contactmessage?> GetContactMessageBYIdAsync(long id);

        public Task<IEnumerable<api_report>> GetAllReportsAsync();
        public Task<api_report?> GetReportByIdAsync(long id);

        public Task<IEnumerable<api_alert>> GetAllRegistrationAlertsAsync();
    }
}
