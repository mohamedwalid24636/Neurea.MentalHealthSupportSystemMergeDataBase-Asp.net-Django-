using AutoMapper;
using Domain.Models;
using Shared.ApiReportDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.MappingProfile
{
    public class ApiReportProfile : Profile
    {
        public ApiReportProfile()
        {
            CreateMap<ApiReportCreateDto, api_report>().ReverseMap();
            CreateMap<ApiReportUpdateDto, api_report>().ReverseMap();
            CreateMap<api_report, ApiReportDetailsDto>().ReverseMap();
        }
    }
}
