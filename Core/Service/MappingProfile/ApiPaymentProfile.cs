using AutoMapper;
using Domain.Models;
using Shared.ApiPaymentDto;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.MappingProfile
{
    public class ApiPaymentProfile : Profile
    {
        public ApiPaymentProfile()
        {
            CreateMap<ApiPaymentCreateDto, api_payment>();
            CreateMap<ApiPaymentUpdateDto, api_payment>();
            CreateMap<api_payment, ApiPaymentDetailsDto>();
        }
    }
}
