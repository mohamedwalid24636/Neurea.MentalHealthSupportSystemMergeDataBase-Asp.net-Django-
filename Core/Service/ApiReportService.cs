using AutoMapper;
using Domain.Models;
using Domain.RepositoriesAbstractions;
using Microsoft.Extensions.Configuration;
using Service.Abstraction;
using Shared.ApiReportDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service
{
    public class ApiReportService(IUnitOfWork _unitOfWork, IMapper _mapper) : IApiReportService
    {
        // CREATE
        public async Task<long> CreateReportAsync(ApiReportCreateDto dto)
        {
            var entity = _mapper.Map<api_report>(dto);
            entity.created_at = DateTimeOffset.UtcNow;

            await _unitOfWork.ApiReports.AddAsync(entity);
            var result = await _unitOfWork.SaveChangesAsync();

            return result > 0 ? 1 : 0;
        }

        // DELETE
        public async Task<bool> DeleteReportAsync(long id)
        {
            var entity = await _unitOfWork.ApiReports.GetByIdAsync(id);
            if (entity == null) return false;

            _unitOfWork.ApiReports.Delete(entity);
             var result = await _unitOfWork.SaveChangesAsync();

            return result > 0;
        }

        // GET ALL
        public async Task<IEnumerable<ApiReportDetailsDto>> GetAllReportsAsync()
        {
            var reports = await _unitOfWork.ApiReports.GetAllAsync();

            return reports.Select(report => new ApiReportDetailsDto
            {
                id = report.id,

                primary_issue_id = report.primary_issue_id,
                name = report.primary_issue?.name,
                code = report.primary_issue?.code,

                details = report.details,

                created_at = report.created_at,

                user_id = report.user_id,

                username = report.user.username,

                first_name = report.user.first_name,

                last_name = report.user.last_name,

                is_active = report.user.is_active,

                mobile_phone = report.user.mobile_phone,

                
            });
        }



        // GET BY ID
        public async Task<ApiReportDetailsDto?> GetReportByIdAsync(long id)
        {
            var report = await _unitOfWork.ApiReports.GetByIdAsync(id);

            if (report == null)
                return null;

            return new ApiReportDetailsDto
            {
                id = report.id,

                primary_issue_id = report.primary_issue_id,
                name = report.primary_issue?.name,
                code = report.primary_issue?.code,

                details = report.details,

                created_at = report.created_at,

                user_id = report.user_id,

                username = report.user.username,

                first_name = report.user.first_name,

                last_name = report.user.last_name,

                is_active = report.user.is_active,

                mobile_phone = report.user.mobile_phone,
            };
        }




        // UPDATE
        public async Task<long> UpdateReportAsync(ApiReportUpdateDto dto)
        {
            var entity = await _unitOfWork.ApiReports.GetByIdAsync(dto.id);
            if (entity == null) return 0;

            _mapper.Map(dto, entity);

            _unitOfWork.ApiReports.Update(entity);
            var result = await _unitOfWork.SaveChangesAsync();

            return result > 0 ? 1 : 0;
        }





        public async Task<long> CreateReportTypeAsync(ApiReportTypeCreateDto dto)
        {
            var entity = new api_reporttype
            {
                name = dto.name,
                code = dto.code
            };

            await _unitOfWork.ApiReports.AddReportTypeAsync(entity);

            var result = await _unitOfWork.SaveChangesAsync();

            return result > 0 ? entity.id : 0;
        }

        public async Task<long> CreateContactCategoryAsync(ApiCreateContactCategoryDto dto)
        {
            var entity = new api_contactcategory
            {
                name = dto.name,
                code = dto.code
            };

            await _unitOfWork.ApiReports.AddContactTypeAsync(entity);

            var result = await _unitOfWork.SaveChangesAsync();

            return result > 0 ? entity.id : 0;
        }


        public async Task<long> CreateContactMessageAsync(ApiCreateContactMessageDto dto)
        {
            var entity = new api_contactmessage
            {
                message = dto.message,
                screenshot = dto.screenshot,
                created_at = dto.created_at,
                category_id = dto.category_id,
                user_id = dto.user_id
            };

            await _unitOfWork.ApiReports.AddContactMessageAsync(entity);

            var result = await _unitOfWork.SaveChangesAsync();

            return result > 0 ? entity.id : 0;
        }




        public async Task<IEnumerable<ApiReportTypeDetailsDto>> GetAllReportTypesAsync()
        {
            var reportTypes = await _unitOfWork.ApiReports.GetAllReportTypesAsync();

            return reportTypes.Select(type => new ApiReportTypeDetailsDto
            {
                id = type.id,
                name = type.name,
                code = type.code
            });
        }



    }
}
