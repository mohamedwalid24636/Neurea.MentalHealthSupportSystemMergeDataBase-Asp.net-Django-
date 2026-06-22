using AutoMapper;
using Domain.Models;
using Shared.Api_TherapistProfileDto;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.MappingProfile
{
    public class ApiTherapistProfileProfile : Profile
    {
        public ApiTherapistProfileProfile()
        {
            CreateMap<api_therapistprofile,ApiTherapistProfileDetailsDto>()
                .ForMember(dest => dest.PictureUrlConfirm, options => options.MapFrom(src=> src.profile_image))
                .ForMember(dest => dest.PictureName,
                                            opt => opt.MapFrom(src => src.profile_image));
                //.ForMember(dest => dest.PictureUrl, options => options.MapFrom<PictureUrlResolver>())

            CreateMap<ApiTherapistProfileDetailsDto, api_therapistprofile>();

            CreateMap<ApiTherapistProfileCreateDto, api_therapistprofile>().ReverseMap();
            CreateMap<ApiTherapistProfileUpdateDto, api_therapistprofile>().ReverseMap();
        }
    }
}
