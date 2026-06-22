using AutoMapper;
using Domain.Models;
using Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.MappingProfile
{
    public class ApiContactMessageProfile : Profile
    {
        public ApiContactMessageProfile() 
        {

            CreateMap<api_contactmessage, ApiContactMessageDetailsDto>();
        
        }
    }
}
