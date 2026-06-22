using Shared.AlertDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.Abstraction
{
    public interface IAlertService
    {
            public Task<IEnumerable<DetailsAlertDto>> GetAllAlertsAsync();
            public Task<DetailsAlertDto> GetAlertByIdAsync(int id);
            public Task<int> CreateAlertAsync(CreateAlertDto createAlertDto);
            public Task<int> UpdateAlertAsync(UpdateAlertDto updateAlertDto);
            public Task<bool> DeleteAlertAsync(int id);
    }
}
