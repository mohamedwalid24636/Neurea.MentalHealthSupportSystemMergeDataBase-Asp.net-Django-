using Domain.Models;
using Domain.RepositoriesAbstractions;
using Microsoft.EntityFrameworkCore;
using Persistanse.Data.DbContexts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.Repostories
{
    public class ApiMedicineRepository(DjangoNeureaTestContext _context) : IApiMedicineRepository
    {
        public async Task<List<api_medicine>> GetAllAsync()
            => await _context.api_medicine.ToListAsync();

        public async Task<api_medicine?> GetByIdAsync(long id)
            => await _context.api_medicine.FindAsync(id);

        public async Task AddAsync(api_medicine entity)
            => await _context.api_medicine.AddAsync(entity);

        public void Update(api_medicine entity)
            => _context.api_medicine.Update(entity);

        public void Delete(api_medicine entity)
            => _context.api_medicine.Remove(entity);

        public async Task SaveChangesAsync()
            => await _context.SaveChangesAsync();


    }
}
