using AutoMapper;
using Domain.Models;
using Shared.ApiUserDtos;
using Shared.SsseionDtos;
using Shared.UserDto;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.MappingProfile
{
    public class ApiUserProfile : Profile
    {
        public ApiUserProfile()
        {
            CreateMap<ApiUserDetailsDto, api_user>().ReverseMap();
            CreateMap<ApiTherapistPatientsDetalisDto, api_user>().ReverseMap();
            CreateMap<api_user,ApiTherapistDetailsDto>().ReverseMap();
            //CreateMap<Create, api_user>();
            //CreateMap<api_session, api_user>();
        }
    }
}
