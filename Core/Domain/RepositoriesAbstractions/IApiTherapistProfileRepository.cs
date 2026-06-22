using Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.RepositoriesAbstractions
{
    public interface IApiTherapistProfileRepository
    {
        Task<api_therapistprofile> GetByIdAsync(long id);
        Task<IEnumerable<api_therapistprofile>> GetAllAsync();
        Task AddAsync(api_therapistprofile entity);
        void Update(api_therapistprofile entity);
        void Delete(api_therapistprofile entity);
        public Task<api_therapistprofile?> GetProfileByTherapistIdAsync(long userId);
    }
}
