using AutoMapper;
using Domain.Models;
using Domain.RepositoriesAbstractions;
using Microsoft.Extensions.Configuration;
using Service.Abstraction;
using Shared.Api_TherapistProfileDto;
using Shared.UserDto;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service
{
    public class ApiTherapistProfileService(IUnitOfWork _unitOfWork, IMapper _mapper, IAttachmentService _AttachementService, IConfiguration _configuration) : IApiTherapistProfileService
    {

        public async Task<ApiTherapistProfileDetailsDto> GetByIdAsync(long id)
        {
            var entity = await _unitOfWork.ApiTherapistProfiles.GetByIdAsync(id);
            return _mapper.Map<ApiTherapistProfileDetailsDto>(entity);
        }

        public async Task<ApiTherapistProfileDetailsDto> GetProfileByUserIdAsync(long userId)
        {
            var entity = await _unitOfWork.ApiTherapistProfiles.GetProfileByTherapistIdAsync(userId);

            if (entity == null)
                throw new KeyNotFoundException("Therapist profile not found");

            return _mapper.Map<ApiTherapistProfileDetailsDto>(entity);
        }

        public async Task<IEnumerable<ApiTherapistProfileDetailsDto>> GetAllAsync()
        {
            var entities = await _unitOfWork.ApiTherapistProfiles.GetAllAsync();
            return _mapper.Map<IEnumerable<ApiTherapistProfileDetailsDto>>(entities);
        }



        public async Task<ApiTherapistProfileDetailsDto> CreateAsync(ApiTherapistProfileCreateDto dto)
        {
            var entity = _mapper.Map<api_therapistprofile>(dto);

            if (dto.Image != null)
            {
                var imagePath = _AttachementService.Upload(dto.Image);

                if (imagePath == null)
                    throw new Exception("Image upload failed");

                var baseUrl = _configuration["Urls:BaseUrl"];

                entity.profile_image = $"{baseUrl}/{imagePath}";
            }

            await _unitOfWork.ApiTherapistProfiles.AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<ApiTherapistProfileDetailsDto>(entity);
        }


        public async Task<ApiTherapistProfileDetailsDto> UpdateAsync(ApiTherapistProfileUpdateDto dto)
        {
            var entity = await _unitOfWork.ApiTherapistProfiles.GetByIdAsync(dto.id);
            if (entity == null) return null;


            /*Handling User Picture*/

            if (dto.PictureName != null && dto.Image != null)      //PictureName != null  ===>  User already has picture   &&   //Image != null ===> User want to update his picture
            {                                                                         // بيقا لازم تمسح الصورة القذيمة الاول
                _AttachementService.Delete(dto.PictureName);
            }

            if (dto.Image != null)                                          //Image != null ===> User want to update his picture 
            {                                                                         // يبقا هترفع صورة جذيذه بعذ ما مسحت القذيمة     او     مفيش صورة قذيمة اصلا و هتضيف واخذه جذيذه علي طول  
                var ImagePath = _AttachementService.Upload(dto.Image);
                if (ImagePath == null) throw new Exception("Image upload failed");  // ===== >  Handle Exception

                var baseUrl = _configuration["Urls:BaseUrl"];
                entity.profile_image = $"{baseUrl}/{ImagePath}";
            }



            _mapper.Map(dto, entity);
            _unitOfWork.ApiTherapistProfiles.Update(entity);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<ApiTherapistProfileDetailsDto>(entity);
        }

        public async Task<bool> DeleteAsync(long id)
        {
            var entity = await _unitOfWork.ApiTherapistProfiles.GetByIdAsync(id);
            if (entity == null) return false;

            _unitOfWork.ApiTherapistProfiles.Delete(entity);



            /*Handle Picture Deletion*/
            if (entity.profile_image != null)
                _AttachementService.Delete(entity.profile_image);                   // Delete User Picture

            var Result = await _unitOfWork.SaveChangesAsync() > 0 ? true : false;
            return Result;
        }




















        public async Task<ApiDetalisAdminProfile> CreateAdminProfileAsync(ApiCreateAdminProfile dto)
        {
            var entity = new api_therapistprofile()
            {
                user_id = dto.user_id,

                // Dummy Values
                specialization = "Admin",
                location = "Admin",
                bio_summary = "Admin Profile",

                years_of_experience = 0,
                patients_count = 0,
                hourly_rate = 0,
                avg_rating = 0,
                review_count = 0
            };



            if (dto.Image != null)
            {
                var imagePath = _AttachementService.Upload(dto.Image);

                if (imagePath == null)
                    throw new Exception("Image upload failed");

                var baseUrl = _configuration["Urls:BaseUrl"];

                entity.profile_image = $"{baseUrl}/{imagePath}";
            }



            await _unitOfWork.ApiTherapistProfiles.AddAsync(entity);

            await _unitOfWork.SaveChangesAsync();



            var user = await _unitOfWork.ApiUsers.GetByIdAsync(dto.user_id);



            return new ApiDetalisAdminProfile
            {
                adminProfile_id = entity.id,

                user_id = user.id,

                username = user.username,

                first_name = user.first_name,
                last_name = user.last_name,

                mobile_phone = user.mobile_phone,

                PictureName = entity.profile_image,
                PictureUrlConfirm = entity.profile_image
            };
        }




        public async Task<ApiDetalisAdminProfile> GetAdminProfileByUserIdAsync(long userId)
        {
            var entity = await _unitOfWork.ApiTherapistProfiles
                .GetProfileByTherapistIdAsync(userId);

            if (entity == null)
                throw new KeyNotFoundException("Admin profile not found");



            var user = await _unitOfWork.ApiUsers.GetByIdAsync(userId);



            return new ApiDetalisAdminProfile
            {
                adminProfile_id = entity.id,

                user_id = user.id,
        

                username = user.username,

                first_name = user.first_name,
                last_name = user.last_name,

                mobile_phone = user.mobile_phone,

                PictureName = entity.profile_image,
                PictureUrlConfirm = entity.profile_image
            };
        }




        public async Task<ApiDetalisAdminProfile> UpdateAdminProfileAsync(ApiUpdateAdminProfile dto)
        {
            var entity = await _unitOfWork.ApiTherapistProfiles
                .GetByIdAsync(dto.adminProfile_id);

            if (entity == null)
                return null;



            var user = await _unitOfWork.ApiUsers
                .GetByIdAsync(dto.user_id);




            // Handle Old Picture Delete
            if (dto.PictureName != null && dto.Image != null)
            {
                _AttachementService.Delete(dto.PictureName);
            }



            // Upload New Image
            if (dto.Image != null)
            {
                var imagePath = _AttachementService.Upload(dto.Image);

                if (imagePath == null)
                    throw new Exception("Image upload failed");

                var baseUrl = _configuration["Urls:BaseUrl"];

                entity.profile_image = $"{baseUrl}/{imagePath}";
            }



            // Update User Data
            user.first_name = dto.first_name;

            user.last_name = dto.last_name;

            user.mobile_phone = dto.mobile_phone;



            _unitOfWork.ApiTherapistProfiles.Update(entity);

            await _unitOfWork.SaveChangesAsync();



            return new ApiDetalisAdminProfile
            {
                adminProfile_id = entity.id,

                user_id = user.id,

                username = user.username,

                first_name = user.first_name,
                last_name = user.last_name,

                mobile_phone = user.mobile_phone,

                PictureName = entity.profile_image,
                PictureUrlConfirm = entity.profile_image
            };
        }




    }
}
