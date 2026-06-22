using Domain.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.RepositoriesAbstractions
{
    public interface IApiReportRepository
    {
        Task<List<api_report>> GetAllAsync();
        Task<api_report?> GetByIdAsync(long id);

        Task AddAsync(api_report entity);
        public Task AddContactMessageAsync(api_contactmessage entity);
        public Task AddContactTypeAsync(api_contactcategory entity);

        void Update(api_report entity);
        void Delete(api_report entity);
        Task SaveChangesAsync();

        Task<List<api_reporttype>> GetAllReportTypesAsync();

        Task AddReportTypeAsync(api_reporttype entity);
    }
}
