using Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.RepositoriesAbstractions
{
    public interface IApiSessionRepository
    {
        Task<List<api_session>> GetAllAsync();
        Task<api_session?> GetByIdAsync(int id);
        Task AddAsync(api_session entity);
        void Update(api_session entity);
        void Delete(api_session entity);
        Task SaveChangesAsync();
    }
}
