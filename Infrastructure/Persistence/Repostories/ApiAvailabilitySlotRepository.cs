using Domain.Models;
using Domain.RepositoriesAbstractions;
using Persistanse.Data.DbContexts;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
namespace Persistence.Repostories
{
    public class ApiAvailabilitySlotRepository : IApiAvailabilitySlotRepository
    {
        private readonly DjangoNeureaTestContext _context;

        public ApiAvailabilitySlotRepository(DjangoNeureaTestContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<api_availabilityslot>> GetAllAvailabilitySlotsByTherapistIdAsync(long therapistId)
        {
            return await _context.api_availabilityslot
                .Where(x => x.therapist_id == therapistId)
                .Include(x => x.patient)
                .Include(x => x.therapist)
                .ThenInclude(t => t.user)
                .ToListAsync();
        }

        public async Task<IEnumerable<api_availabilityslot>> GetAllAsync()
        {
            return await _context.api_availabilityslot
                .Include(x => x.patient)
                .Include(x => x.therapist)
                .ThenInclude(t => t.user)
                .ToListAsync();
        }

        public async Task<api_availabilityslot?> GetByIdAsync(long id)
        {
            return await _context.api_availabilityslot
                .Include(x => x.patient)
                .Include(x => x.therapist)
                .ThenInclude(t => t.user)
                .FirstOrDefaultAsync(x => x.id == id);
        }
        public async Task AddRangeAsync(IEnumerable<api_availabilityslot> entities)
        {
            await _context.api_availabilityslot.AddRangeAsync(entities);
        }


        public async Task AddAsync(api_availabilityslot entity)
            => await _context.api_availabilityslot.AddAsync(entity);

        public void Update(api_availabilityslot entity)
            => _context.api_availabilityslot.Update(entity);

        public void Delete(api_availabilityslot entity)
            => _context.api_availabilityslot.Remove(entity);
    }

}
