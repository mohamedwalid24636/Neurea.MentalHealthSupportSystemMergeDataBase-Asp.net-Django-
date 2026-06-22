using AutoMapper;
using Domain.Models;
using Microsoft.Extensions.Configuration;
using Shared.Api_TherapistProfileDto;
using Shared.UserDto;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.MappingProfile
{

    public class PictureUrlResolver(IConfiguration _Configuration) : IValueResolver<api_therapistprofile, ApiTherapistProfileDetailsDto, string>
    {
        public string Resolve(api_therapistprofile source, ApiTherapistProfileDetailsDto destination, string destMember, ResolutionContext context)
        {
            if (string.IsNullOrEmpty(source.profile_image))

                return string.Empty;

            else
            {
                //var Url = $"https://localhost:7147/{source.PictureUrl}";
                var Url = $"{_Configuration.GetSection("Urls")["BaseUrl"]}/{source.profile_image}";

                return Url;
            }
        }
    }


}
