using Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.RepositoriesAbstractions
{
    public interface IApiAvailabilitySlotRepository
    {
        Task<IEnumerable<api_availabilityslot>> GetAllAsync();
        Task<api_availabilityslot?> GetByIdAsync(long id);
        Task AddAsync(api_availabilityslot entity);
        Task AddRangeAsync(IEnumerable<api_availabilityslot> entities);
        void Update(api_availabilityslot entity);
        void Delete(api_availabilityslot entity);
        public Task<IEnumerable<api_availabilityslot>> GetAllAvailabilitySlotsByTherapistIdAsync(long therapistId);
    }
}
