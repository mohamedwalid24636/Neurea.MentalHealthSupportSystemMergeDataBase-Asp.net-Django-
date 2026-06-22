using Shared.SsseionDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.Abstraction
{
    public interface IApiSessionService
    {
        Task<int> CreateSessionAsync(CreateApiSessionDto createApiSessionDto);

        Task<bool> DeleteSessionAsync(int id);

        Task<IEnumerable<ApiSessionDetailsDto>> GetAllSessionsAsync();

        Task<ApiSessionDetailsDto> GetSessionByIdAsync(int id);

        Task<int> UpdateSessionAsync(UpdateApiSessionDto updateApiSessionDto);

        Task<bool> ChangeSessionStatusAsync(int sessionId, string status);

        Task<bool> ChangeAttendanceAsync(int sessionId, bool attendance);
        Task<bool> ChangeSessionReportAsync(int sessionId, string report);
    }
}
