using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.RepositoriesAbstractions
{
    public interface IUnitOfWork
    {

        IApiAvailabilitySlotRepository ApiAvailabilitySlots { get; }
        IApiTherapistProfileRepository ApiTherapistProfiles { get; }
        IApiBlogPostRepository ApiBlogPosts { get; }
        IApiReportRepository ApiReports { get; }
        IApiPaymentRepository ApiPayments { get; }
        IApiUserRepository ApiUsers { get; }
        IApiMedicineRepository ApiMedicines { get; }
        IApiAdminRepository ApiAdmins { get; }
        Task<int> SaveChangesAsync();

    }
}
