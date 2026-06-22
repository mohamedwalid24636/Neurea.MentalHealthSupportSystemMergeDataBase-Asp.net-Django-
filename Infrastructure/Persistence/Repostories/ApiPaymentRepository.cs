using Domain.Models;
using Domain.RepositoriesAbstractions;
using Microsoft.EntityFrameworkCore;
using Persistanse.Data.DbContexts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.Repostories
{
    public class ApiPaymentRepository(DjangoNeureaTestContext _context) : IApiPaymentRepository
    {
        public async Task<List<api_payment>> GetAllAsync()
           => await _context.api_payment.ToListAsync();

        public async Task<api_payment?> GetByIdAsync(long id)
            => await _context.api_payment.FindAsync(id);

        public async Task AddAsync(api_payment entity)
            => await _context.api_payment.AddAsync(entity);

        public void Update(api_payment entity)
            => _context.api_payment.Update(entity);

        public void Delete(api_payment entity)
            => _context.api_payment.Remove(entity);

        public async Task SaveChangesAsync()
            => await _context.SaveChangesAsync();
    }
}
