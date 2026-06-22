using Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.RepositoriesAbstractions
{
    public interface IApiPaymentRepository
    {
        Task<List<api_payment>> GetAllAsync();
        Task<api_payment?> GetByIdAsync(long id);
        Task AddAsync(api_payment entity);
        void Update(api_payment entity);
        void Delete(api_payment entity);
        Task SaveChangesAsync();
    }
}
