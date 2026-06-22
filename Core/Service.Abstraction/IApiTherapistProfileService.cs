using Shared.Api_TherapistProfileDto;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.Abstraction
{
    public interface IApiTherapistProfileService 
    {
        Task<ApiTherapistProfileDetailsDto> GetByIdAsync(long id);
        public Task<ApiTherapistProfileDetailsDto> GetProfileByUserIdAsync(long userId);
        Task<IEnumerable<ApiTherapistProfileDetailsDto>> GetAllAsync();
        Task<ApiTherapistProfileDetailsDto> CreateAsync(ApiTherapistProfileCreateDto dto);
        Task<ApiTherapistProfileDetailsDto> UpdateAsync(ApiTherapistProfileUpdateDto dto);
        Task<bool> DeleteAsync(long id);


        Task<ApiDetalisAdminProfile> CreateAdminProfileAsync(ApiCreateAdminProfile dto);

        Task<ApiDetalisAdminProfile> GetAdminProfileByUserIdAsync(long userId);

        Task<ApiDetalisAdminProfile> UpdateAdminProfileAsync(ApiUpdateAdminProfile dto);
    }
}
