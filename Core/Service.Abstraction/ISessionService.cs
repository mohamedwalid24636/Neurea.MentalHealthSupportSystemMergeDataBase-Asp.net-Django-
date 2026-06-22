using Shared.MedicineDtos;
using Shared.SsseionDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.Abstraction
{
    public interface ISessionService
    {
        public Task<IEnumerable<ApiSessionDetailsDto>> GetAllSessionsAsync();
        public Task<ApiSessionDetailsDto> GetSessionByIdAsync(int id);
        public Task<int> CreateSessionAsync(CreateApiSessionDto createSessionDto);
        public Task<int> UpdateSessionAsync(UpdateApiSessionDto updateSessionDto);
        public Task<bool> DeleteSessionAsync(int id);
    }
}
