using AutoMapper;
using Domain.RepositoriesAbstractions;
using Microsoft.Extensions.Configuration;
using Microsoft.Identity.Client;
using Service.Abstraction;
using Shared;
using Shared.ApiAlertDtos;
using Shared.ApiReportDtos;
using Shared.ApiUserDtos;
using Shared.UserDto;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service
{
    public class ApiAdminService(IUnitOfWork _unitOfWork, IMapper _mapper, IConfiguration _configuration) : IApiAdminService
    {
        public async Task<IEnumerable<ApiUserDetailsDto?>> GetAllUsersAsync()
        {
          var Repo = await _unitOfWork.ApiAdmins.GetAllUsersAsync();
          return _mapper.Map<IEnumerable<ApiUserDetailsDto?>>(Repo);
        }
        public async Task<IEnumerable<ApiTherapistDetailsDto?>> GetAllTherapistsAsync()
        {
            var Repo = await _unitOfWork.ApiAdmins.GetAlltherapistsAsync();
            return _mapper.Map<IEnumerable<ApiTherapistDetailsDto?>>(Repo);
        }


        public async Task<ApiUserDetailsDto?> GetByIdAsync(long id)
        {
            var Repo = await _unitOfWork.ApiAdmins.GetByIdAsync(id);
            return _mapper.Map<ApiUserDetailsDto?>(Repo);
        }


        public async Task<bool> ActivateUser(ApiActivateAccountDto apiActivateAccountDto)
        {
            await _unitOfWork.ApiAdmins.ActivateUser(apiActivateAccountDto.id, apiActivateAccountDto.is_active);
            try
            {
                var result = await _unitOfWork.SaveChangesAsync();
                return result > 0;
            }
            catch (Exception ex)
            {
                throw new Exception($"SaveChanges failed: {ex.Message}", ex);
            }

        }


        public async Task<bool> UpdateAccountRole(ApiUpdateAccountRoleDto dto)
        {
            await _unitOfWork.ApiAdmins.UpdateAccountRole(dto.id, dto.role.ToString());

            try
            {
                var result = await _unitOfWork.SaveChangesAsync();

                return result > 0;
            }
            catch (Exception ex)
            {
                throw new Exception($"SaveChanges failed: {ex.Message}", ex);

            }
         
        }

        public async Task<IEnumerable<ApiContactMessageDetailsDto?>> GetAllContactMessageAsync()
        {
            var repo = await _unitOfWork.ApiAdmins.GetAllContactMessageAsync();

            return repo.Select(contact => new ApiContactMessageDetailsDto
            {
                // Contact Message
                id = contact.id,
                message = contact.message,
                screenshot = $"{_configuration.GetSection("Urls:DjangoMediaUrl").Value}{contact.screenshot}",
                created_at = contact.created_at,

                // Category
                category_id = contact.category_id,
                name = contact.category?.name,
                code = contact.category?.code,

                // User
                user_id = contact.user.id,
                username = contact.user.username,
                first_name = contact.user.first_name,
                last_name = contact.user.last_name,
                is_active = contact.user.is_active,
                mobile_phone = contact.user.mobile_phone,
                role = contact.user.role
            });
        }


        public async Task<ApiContactMessageDetailsDto?> GetContactMessageByIdAsync(long id)
        {
            var contact = await _unitOfWork.ApiAdmins.GetContactMessageBYIdAsync(id);

            if (contact == null)
                return null;                                 // Handle not found case, 

            return new ApiContactMessageDetailsDto()
            {
                // Contact Message
                id = contact.id,
                message = contact.message,
                screenshot = $"{_configuration.GetSection("Urls:DjangoMediaUrl").Value}{contact.screenshot}",
                created_at = contact.created_at,

                // Category
                category_id = contact.category_id,
                name = contact.category?.name,
                code = contact.category?.code,

                // User
                user_id = contact.user.id,
                username = contact.user.username,
                first_name = contact.user.first_name,
                last_name = contact.user.last_name,
                is_active = contact.user.is_active,
                mobile_phone = contact.user.mobile_phone,
                role = contact.user.role
            };
        }


        public async Task<IEnumerable<ApiReportDetailsDto?>> GetAllReportsAsync()
        {
            var repo = await _unitOfWork.ApiAdmins.GetAllReportsAsync();

            return repo.Select(report => new ApiReportDetailsDto
            {
                id = report.id,

                primary_issue_id = report.primary_issue_id,
                name = report.primary_issue?.name,
                code = report.primary_issue?.code,
                
                details = report.details,
                created_at = report.created_at,

                user_id = report.user.id,
                username = report.user.username,
                first_name = report.user.first_name,
                last_name = report.user.last_name,
                is_active = report.user.is_active,
                mobile_phone = report.user.mobile_phone,
               
            });
        }

        public async Task<ApiReportDetailsDto?> GetReportByIdAsync(long id)
        {
            var report = await _unitOfWork.ApiAdmins.GetReportByIdAsync(id);

            if (report == null)
                return null;                                // Handle not found case,

            return new ApiReportDetailsDto
            {
                id = report.id,

                primary_issue_id = report.primary_issue_id,
                name = report.primary_issue?.name,
                code = report.primary_issue?.code,
                details = report.details,

                user_id = report.user.id,
                username = report.user.username,
                first_name = report.user.first_name,
                last_name = report.user.last_name,
                is_active = report.user.is_active,
                mobile_phone = report.user.mobile_phone,
                
            };
        }

        public async Task<IEnumerable<ApiAlertDetailsDto?>> GetAllRegistrationAlertsAsync()
        {
            var repo = await _unitOfWork.ApiAdmins.GetAllRegistrationAlertsAsync();

            return repo.Select(alert => new ApiAlertDetailsDto
            {
                alert_id = alert.alert_id,
                message = alert.message,
                type = alert.type,
                created_at = alert.created_at,
                

                // User
                user_id = alert.user.id,
                username = alert.user.username,
                first_name = alert.user.first_name,
                last_name = alert.user.last_name,
                role = alert.user.role,
                mobile_phone = alert.user.mobile_phone,
                is_active = alert.user.is_active
            });
        }


    }
}
