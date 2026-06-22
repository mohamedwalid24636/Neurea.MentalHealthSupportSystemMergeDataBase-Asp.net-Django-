using AutoMapper;
using Domain.Models;
using Shared.MedicineDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.MappingProfile
{
    public class ApiMedicineProfile : Profile
    {
        public ApiMedicineProfile()
        {

            // ================= ENTITY -> DETAILS DTO =================
            CreateMap<api_medicine, ApiMedicineDetailsDto>().ReverseMap();

            // ================= CREATE DTO -> ENTITY =================
            CreateMap<ApiMedicineCreateDto, api_medicine>().ReverseMap();

            // ================= UPDATE DTO -> ENTITY =================
            CreateMap<ApiMedicineUpdateDto, api_medicine>().ReverseMap();
               
        
        }
          
    }
}
