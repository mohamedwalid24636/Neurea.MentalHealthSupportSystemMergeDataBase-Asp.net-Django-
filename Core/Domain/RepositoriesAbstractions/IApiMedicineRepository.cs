using Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.RepositoriesAbstractions
{
    public interface IApiMedicineRepository
    {
        Task<List<api_medicine>> GetAllAsync();

        Task<api_medicine?> GetByIdAsync(long id);

        Task AddAsync(api_medicine entity);

        void Update(api_medicine entity);

        void Delete(api_medicine entity);

        Task SaveChangesAsync();

    }
}
