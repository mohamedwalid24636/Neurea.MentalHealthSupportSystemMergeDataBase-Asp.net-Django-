using Shared.EmergencyContactDtos;
using Shared.MedicineDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.Abstraction.Drafts
{
    public interface IEmergencyContactService
    {
        public Task<IEnumerable<DetailsEmgContactDto>> GetAllEmergencyContactsAsync();
        public Task<DetailsEmgContactDto> GetEmergencyContactByIdAsync(int id);
        public Task<int> CreateEmergencyContactAsync(CreateEmgContactDto createEmgContactDto);
        public Task<int> UpdateEmergencyContactAsync(UpdateEmgContactDto updateEmgContactDto);
        public Task<bool> DeleteEmergencyContactAsync(int id);
    }
}
