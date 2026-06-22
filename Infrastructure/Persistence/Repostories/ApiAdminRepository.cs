using Domain.Models;
using Domain.RepositoriesAbstractions;
using Microsoft.EntityFrameworkCore;
using Persistanse.Data.DbContexts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.Repostories
{
    public class ApiAdminRepository(DjangoNeureaTestContext _context) : IApiAdminRepository
    {



        public async Task<IEnumerable<api_user>> GetAlltherapistsAsync()
        {
            return await _context.api_user.Where(u => u.role == "therapist").ToListAsync();
        }

        public async Task<IEnumerable<api_user>> GetAllUsersAsync()
        {
            return await _context.api_user.Where(u => u.role == "patient").ToListAsync();
        }

        public async Task<api_user?> GetByIdAsync(long id)
        {
            return await _context.api_user
                .FindAsync(id);
        }



        public async Task ActivateUser(long id, bool Active)
        {
            var user = await _context.api_user.FindAsync(id);
            if (user != null)
            {
              user.is_active = Active;
            }
        }

        public async Task UpdateAccountRole(long id, string role)
        {
            var user = await _context.api_user.FindAsync(id);

            if (user != null)
            {
                user.role = role;
            }
        }

        public async Task<IEnumerable<api_contactmessage>> GetAllContactMessageAsync()
        {
           return await _context.api_contactmessage.Include(c => c.user)
                                                   .Include(c => c.category)
                                                   .ToListAsync();
        }


        public async Task<api_contactmessage?> GetContactMessageBYIdAsync(long id)
                => await _context.api_contactmessage.Include(c => c.user)
                                                    .Include(c => c.category)
                                                    .FirstOrDefaultAsync(c => c.id == id);
            

        

        public async Task<IEnumerable<api_report>> GetAllReportsAsync()
                => await _context.api_report.Include(r => r.user)
                                            .Include(r => r.primary_issue)
                                            .ToListAsync();

        public async Task<api_report?> GetReportByIdAsync(long id)
            => await _context.api_report.Include(r => r.user)
                                        .Include(r=>r.primary_issue)
                                        .FirstOrDefaultAsync(r => r.id == id);

        public async Task<IEnumerable<api_alert>> GetAllRegistrationAlertsAsync() => await _context.api_alert.Where(a => a.type == "registration").Include(a => a.user).ToListAsync();






    }
}
