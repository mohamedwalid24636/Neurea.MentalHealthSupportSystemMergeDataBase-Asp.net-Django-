using Domain.Models;
using Domain.RepositoriesAbstractions;
using Microsoft.EntityFrameworkCore;
using Persistanse.Data.DbContexts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.Repostories
{
    public class ApiBlogPostRepository(DjangoNeureaTestContext _context) : IApiBlogPostRepository
    {
        public async Task<List<api_blogpost>> GetAllAsync()
            => await _context.api_blogpost.ToListAsync();

        public async Task<api_blogpost?> GetByIdAsync(int id)
            => await _context.api_blogpost.FindAsync(id);

        public async Task AddAsync(api_blogpost entity)
            => await _context.api_blogpost.AddAsync(entity);

        public void Update(api_blogpost entity)
            => _context.api_blogpost.Update(entity);

        public void Delete(api_blogpost entity)
            => _context.api_blogpost.Remove(entity);

        public async Task SaveChangesAsync()
            => await _context.SaveChangesAsync();
    }
}
