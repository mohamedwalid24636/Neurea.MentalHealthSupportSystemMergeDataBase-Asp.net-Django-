using Shared.ApiReportDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.Abstraction
{
    public interface IApiReportService
    {
        Task<long> CreateReportAsync(ApiReportCreateDto dto);
        Task<bool> DeleteReportAsync(long id);
        Task<IEnumerable<ApiReportDetailsDto>> GetAllReportsAsync();
        Task<ApiReportDetailsDto?> GetReportByIdAsync(long id);
        Task<long> UpdateReportAsync(ApiReportUpdateDto dto);
        Task<long> CreateReportTypeAsync(ApiReportTypeCreateDto dto);
        Task<long> CreateContactCategoryAsync(ApiCreateContactCategoryDto dto);
        Task<long> CreateContactMessageAsync(ApiCreateContactMessageDto dto);
        Task<IEnumerable<ApiReportTypeDetailsDto>> GetAllReportTypesAsync();
    }
}
