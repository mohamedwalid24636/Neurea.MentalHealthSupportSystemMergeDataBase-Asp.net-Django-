using AutoMapper;
using Domain.Models;
using Shared.ApiBlogPostDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.MappingProfile
{
    public class ApiBlogPostProfile : Profile
    {
        public ApiBlogPostProfile()
        {
            CreateMap<ApiBlogPostCreateDto, api_blogpost>().ReverseMap();
            CreateMap<ApiBlogPostUpdateDto, api_blogpost>().ReverseMap();
            CreateMap<api_blogpost, ApiBlogPostDetailsDto>().ReverseMap();

        }
    }
}
