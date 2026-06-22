using Shared;
using Shared.ApiAlertDtos;
using Shared.ApiReportDtos;
using Shared.ApiUserDtos;
using Shared.UserDto;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.Abstraction
{
    public interface IApiAdminService
    {
        public  Task<IEnumerable<ApiUserDetailsDto?>> GetAllUsersAsync();
        public  Task<IEnumerable<ApiTherapistDetailsDto?>> GetAllTherapistsAsync();
        public  Task<ApiUserDetailsDto?> GetByIdAsync(long id);
        public Task<bool> ActivateUser(ApiActivateAccountDto apiActivateAccountDto);
        Task<bool> UpdateAccountRole(ApiUpdateAccountRoleDto dto);

        public Task<IEnumerable<ApiContactMessageDetailsDto?>> GetAllContactMessageAsync();
        public Task<ApiContactMessageDetailsDto?> GetContactMessageByIdAsync(long id);
        public Task<IEnumerable<ApiReportDetailsDto?>> GetAllReportsAsync();
        public Task<ApiReportDetailsDto?> GetReportByIdAsync(long id);
        public Task<IEnumerable<ApiAlertDetailsDto?>> GetAllRegistrationAlertsAsync();
    }
}
       