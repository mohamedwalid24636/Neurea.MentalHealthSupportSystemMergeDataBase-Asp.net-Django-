using Domain.Models;
using Domain.RepositoriesAbstractions;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Persistanse.Data.DbContexts;
using Microsoft.Identity.Client;
namespace Persistence.Repostories
{
    public class ApiUserRepository(DjangoNeureaTestContext _context ) : IApiUserRepository
    {

        public async Task<IEnumerable<api_user>> GetAllAsync()
        {
            return await _context.api_user.ToListAsync();
        }


        public async Task<api_user?> GetByIdAsync(long id)
        {
            return await _context.api_user
                .FirstOrDefaultAsync(x => x.id == id);
        }
        public async Task<api_user?> GetByEmailAsync(string email)
        {
            return await _context.api_user
                .FirstOrDefaultAsync(x => x.email == email);
        }

        public async Task<bool> UpdateRoleAsync(long userId, string role)
        {
            var user = await _context.api_user
                .FirstOrDefaultAsync(x => x.id == userId);

            if (user == null)
                return false;

            user.role = role;

            await _context.SaveChangesAsync();
            return true;
        }


        //Get Patients Of A Therapist
        //public async Task<IEnumerable<api_user>> GetPatientsByTherapistIdAsync(long therapistId)
        //{
        //    return await _context.api_patienttherapist
        //        .Include(pt => pt.patient)
        //            .ThenInclude(p => p.api_moodlog.OrderByDescending(m => m.created_at).Take(1))

        //        .Where(pt => pt.therapist_id == therapistId && pt.is_active)
        //        .Select(pt => pt.patient)  // نرجع الـ patient نفسه
        //        .ToListAsync();
        //}



        public async Task<IEnumerable<api_user>> GetPatientsByTherapistIdAsync(long therapistId)
        {
            return await _context.api_patienttherapist
                .Where(pt => pt.therapist_id == therapistId && pt.is_active)

                .Include(pt => pt.patient)
                    .ThenInclude(p => p.api_moodlog)

                .Include(pt => pt.patient)
                    .ThenInclude(p => p.api_sessionpatient)
                .Include(pt => pt.patient)
                    .ThenInclude(p => p.api_patientprofile)

                .Select(pt => pt.patient)

                .ToListAsync();
        }

















        //Get Therapist Sessions By Therapist Id
        public async Task<IEnumerable<api_session>> GetSessionsByTherapistIdAsync(long therapistId)
        {
            return await _context.api_session
                .Where(s => s.therapist_id == therapistId && s.session_date > DateTimeOffset.Now)
                .Include(s => s.patient) // ده المهم 👈
                .ToListAsync();
        }



        // Get Therapist Mood Logs By Therapist Id  of his Patients 
        public async Task<IEnumerable<api_moodlog>> GetMoodLogsByTherapistId(long therapistId)
        {
            return await _context.api_patienttherapist
                .Where(pt => pt.therapist_id == therapistId && pt.is_active)
                .SelectMany(pt => pt.patient.api_moodlog)
                .Include(m => m.user)
                .OrderByDescending(m => m.created_at)
                .ToListAsync();
        }






        /*  ================================================  */

        // Get Count Of Patients For A Therapist
        public async Task<int> GetPatientsCountByTherapistIdAsync(long therapistId)
        {
            return await _context.api_patienttherapist
                .Where(pt => pt.therapist_id == therapistId && pt.is_active)
                .Select(pt => pt.patient_id)
                .Distinct()
                .CountAsync();
        }


        // Get Total Earnings For A Therapist
        public async Task<decimal> GetTherapistTotalEarningsAsync(long therapistId)
        {
            return await _context.api_user
                .Where(u => u.id == therapistId)
                .SelectMany(u => u.api_therapistprofile.api_payment)
                .SumAsync(p => p.amount);
        }


        // Get Count Of Completed Sessions For A Therapist
        public async Task<int> GetCompletedSessionsCountAsync(long therapistId)
        {
            return await _context.api_user
                .Where(u => u.id == therapistId)
                .SelectMany(u => u.api_sessiontherapist)
                .Where(s => s.attendance == true)
                .CountAsync();
        }


        /* ========================================================  */










        // Get Payments For A Therapist By Therapist Id
        public async Task<IEnumerable<api_payment>> GetTherapistPaymentsAsync(long therapistId)
        {
            return await _context.api_user
                .Where(u => u.id == therapistId)
                .SelectMany(u => u.api_therapistprofile.api_payment)
                .Include(p => p.patient)
                .OrderByDescending(p => p.created_at)
                .ToListAsync();
        }

        //Get User's Medicine For A Therapist By Therapist Id
        public async Task<IEnumerable<api_medicine>> GetMedicinesByTherapistIdAsync(long therapistId)
        {
            return await _context.api_patienttherapist
                .Where(pt => pt.therapist_id == therapistId && pt.is_active)
                .SelectMany(pt => pt.patient.api_medicinepatient).Where(m=>m.prescribed_by_id == therapistId) // 👈 دي السحر هنا
                .Include(m => m.patient) // عشان تجيب بيانات اليوزر لو محتاجها
                .ToListAsync();
        }









        // Get Therapist Booking Notifications
        public async Task<IEnumerable<api_alert>> GetTherapistBookingNotificationsAsync(long therapistId)
        {
            return await _context.api_alert

                .Where(a =>
                    a.type.ToLower() == "appointment" &&

                    a.api_session.Any(s => s.therapist_id == therapistId)
                )

                .Include(a => a.user)

                .OrderByDescending(a => a.created_at)

                .ToListAsync();
        }




    }
}
