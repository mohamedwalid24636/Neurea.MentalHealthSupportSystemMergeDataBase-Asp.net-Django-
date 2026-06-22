using Domain.Models;
using Domain.RepositoriesAbstractions;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Persistanse.Data.DbContexts;
namespace Persistence.Repostories
{
    public class ApiSessionRepository : IApiSessionRepository
    {
        private readonly DjangoNeureaTestContext _context;

        public ApiSessionRepository(DjangoNeureaTestContext context)
        {
            _context = context;
        }

        public async Task<List<api_session>> GetAllAsync()
            => await _context.api_session.ToListAsync();

        public async Task<api_session?> GetByIdAsync(int id)
            => await _context.api_session.FindAsync(id);

        public async Task AddAsync(api_session entity)
            => await _context.api_session.AddAsync(entity);

        public void Update(api_session entity)
            => _context.api_session.Update(entity);

        public void Delete(api_session entity)
            => _context.api_session.Remove(entity);

        public async Task SaveChangesAsync()
            => await _context.SaveChangesAsync();
    }
}
