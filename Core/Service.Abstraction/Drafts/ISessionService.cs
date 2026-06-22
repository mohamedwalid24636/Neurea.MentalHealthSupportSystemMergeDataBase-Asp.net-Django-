using Shared.SsseionDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.Abstraction.Drafts
{
    public interface ISessionService 
    {
       
        public Task<ApiSessionDetailsDto> GetSessionById(int id);   
        public Task<IEnumerable<ApiSessionDetailsDto>> GetAllSessions();  
        public Task<int> CreateSessionAsync(CreateApiSessionDto CreateSessionDto);

        public Task<int> UpdateSession (UpdateApiSessionDto UpdateSessionDto);

        public Task<bool> DeleteSession(int id);
   


    }
}
