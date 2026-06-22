using Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.RepositoriesAbstractions
{
    public interface IApiBlogPostRepository
    {
        Task<List<api_blogpost>> GetAllAsync();
        Task<api_blogpost?> GetByIdAsync(int id);
        Task AddAsync(api_blogpost entity);
        void Update(api_blogpost entity);
        void Delete(api_blogpost entity);
        Task SaveChangesAsync();
    }
}
