using AutoMapper;
using Domain.Models;
using Shared.AvailabiltySlotDtsos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.MappingProfile
{
    public class ApiAvailabilitySlotProfile : Profile
    {
        public ApiAvailabilitySlotProfile()
        {
            CreateMap<Api_AvailabilitySlotDetailsDto, api_availabilityslot>().ReverseMap();
            CreateMap<Api_AvailabilitySlotUpdateDto, api_availabilityslot>().ReverseMap();
            CreateMap<Api_AvailabilitySlotCreateDto, api_availabilityslot>().ReverseMap();
          
        }
    }
}
