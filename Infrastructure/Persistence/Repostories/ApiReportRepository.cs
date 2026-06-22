using Domain.Models;
using Domain.RepositoriesAbstractions;
using Persistanse.Data.DbContexts;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
namespace Persistence.Repostories
{
    public class ApiReportRepository(DjangoNeureaTestContext _context) : IApiReportRepository
    {
        public async Task<List<api_report>> GetAllAsync()
              => await _context.api_report
                  .Include(r => r.primary_issue)
                  .Include(r => r.user) // (اختياري لو محتاج المستخدم)
                  .ToListAsync();

        public async Task<api_report?> GetByIdAsync(long id)
            => await _context.api_report
                .Include(r => r.primary_issue)
                .Include(r => r.user)
                .FirstOrDefaultAsync(r => r.id == id);

        public async Task AddAsync(api_report entity)
            => await _context.api_report.AddAsync(entity);


        public async Task AddContactMessageAsync(api_contactmessage entity)
           => await _context.api_contactmessage.AddAsync(entity);


        public async Task AddContactTypeAsync(api_contactcategory entity)
           => await _context.api_contactcategory.AddAsync(entity);



        public void Update(api_report entity)
            => _context.api_report.Update(entity);

        public void Delete(api_report entity)
            => _context.api_report.Remove(entity);

        public async Task SaveChangesAsync()
            => await _context.SaveChangesAsync();



        public async Task<List<api_reporttype>> GetAllReportTypesAsync()
    => await _context.api_reporttype.ToListAsync();

        public async Task AddReportTypeAsync(api_reporttype entity)
            => await _context.api_reporttype.AddAsync(entity);
    }
}
