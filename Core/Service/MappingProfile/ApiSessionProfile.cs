using AutoMapper;
using Domain.Models;
using Shared.SsseionDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.MappingProfile
{
    public class ApiSessionProfile : Profile
    {
        public ApiSessionProfile()
        {
            CreateMap<CreateApiSessionDto, api_session>();
            CreateMap<UpdateApiSessionDto, api_session>();
            CreateMap<api_session, ApiSessionDetailsDto>();
        }
    }
}
