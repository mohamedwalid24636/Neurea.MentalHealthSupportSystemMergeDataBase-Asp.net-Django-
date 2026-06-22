using Domain.Models;
using Domain.RepositoriesAbstractions;
using Microsoft.EntityFrameworkCore;
using Persistanse.Data.DbContexts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.Repostories
{
    public class ApiTherapistProfileRepository(DjangoNeureaTestContext _context) : IApiTherapistProfileRepository
    {
        public async Task<api_therapistprofile?> GetByIdAsync(long id)
            => await _context.api_therapistprofile.FindAsync(id);

        public async Task<api_therapistprofile?> GetProfileByTherapistIdAsync(long userId)
        {
            return await _context.api_therapistprofile
                .FirstOrDefaultAsync(t => t.user_id == userId);
        }
        public async Task<IEnumerable<api_therapistprofile>> GetAllAsync()
            => await _context.api_therapistprofile.ToListAsync();

        public async Task AddAsync(api_therapistprofile entity)
            => await _context.api_therapistprofile.AddAsync(entity);

        public void Update(api_therapistprofile entity)
            => _context.api_therapistprofile.Update(entity);

        public void Delete(api_therapistprofile entity)
            => _context.api_therapistprofile.Remove(entity);
    }
}
