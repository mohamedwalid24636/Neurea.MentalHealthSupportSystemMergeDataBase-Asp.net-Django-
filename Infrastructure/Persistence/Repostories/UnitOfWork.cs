using Domain.Models;
using Domain.RepositoriesAbstractions;
using Microsoft.Identity.Client;
using Persistanse.Data.DbContexts;
using Persistence.Repostories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;              
using System.Threading.Tasks;

namespace Persistence.Repositories
{
    public class UnitOfWork(DjangoNeureaTestContext _context ,
        IApiAvailabilitySlotRepository availabilitySlotRepository ,
        IApiTherapistProfileRepository apitherapistProfileRepository ,
        IApiBlogPostRepository blogPostRepository,
        IApiReportRepository reportRepository,
        IApiPaymentRepository paymentRepository ,
        IApiUserRepository userRepository,
        IApiMedicineRepository medicineRepository,
        IApiAdminRepository adminRepository) : IUnitOfWork
    {
       
        public IApiAvailabilitySlotRepository ApiAvailabilitySlots { get; } = availabilitySlotRepository;
        public IApiTherapistProfileRepository ApiTherapistProfiles { get; } = apitherapistProfileRepository;
        public IApiBlogPostRepository ApiBlogPosts { get; } = blogPostRepository;
        public IApiPaymentRepository ApiPayments { get; } = paymentRepository;

        public IApiReportRepository ApiReports { get; } = reportRepository;
        public IApiMedicineRepository ApiMedicines { get; } = medicineRepository;
        public IApiUserRepository ApiUsers { get; } = userRepository;
        public IApiAdminRepository ApiAdmins { get; } = adminRepository;
        public async Task<int> SaveChangesAsync()
        {
            var Result = await _context.SaveChangesAsync();
            return Result;
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}


//Unit Of work Impelementation Ways 
//1- By Dependency Injection Container (DI Container) => We Register Each Repository Separately In DI Container And Then Inject Them In Services That Need Them
//2- By Lazy Loading Impelementation 
//3- By Creating Function Create Repository by Dictionary Check or Store



