using AutoMapper;
using Domain.RepositoriesAbstractions;
using Service.Abstraction;
using Shared;
using Shared.ApiUserDtos;
using Shared.UserDto;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service
{
    public class ApiUserService(IUnitOfWork _unitOfWork, IMapper _mapper) : IApiUserService
    {


        public async Task<IEnumerable<ApiUserDetailsDto>> GetAllAsync()
        {
            var users = await _unitOfWork.ApiUsers.GetAllAsync();
            return _mapper.Map<IEnumerable<ApiUserDetailsDto>>(users);
        }

        public async Task<ApiUserDetailsDto?> GetByIdAsync(long id)
        {
            var user = await _unitOfWork.ApiUsers.GetByIdAsync(id);

            if (user == null)
                return null;

            return _mapper.Map<ApiUserDetailsDto>(user);
        }

        //public async Task<IEnumerable<ApiTherapistPatientsDetalisDto>> GetPatientsByTherapistIdAsync(long therapistId)
        //{
        //    var patients = await _unitOfWork.ApiUsers.GetPatientsByTherapistIdAsync(therapistId);
        //    return _mapper.Map<IEnumerable<ApiTherapistPatientsDetalisDto>>(patients);
        //}

        public async Task<IEnumerable<ApiTherapistPatientsDetalisDto>> GetPatientsByTherapistIdAsync(long therapistId)
        {
            var patients = await _unitOfWork.ApiUsers.GetPatientsByTherapistIdAsync(therapistId);

            var result = patients.Select(p =>
            {
                var lastMood = p.api_moodlog
                    .OrderByDescending(m => m.created_at)
                    .FirstOrDefault();

                var nextSession = p.api_sessionpatient
                    .Where(s => s.session_date > DateTimeOffset.Now && s.therapist_id == therapistId)
                    .OrderBy(s => s.session_date)
                    .FirstOrDefault();

                return new ApiTherapistPatientsDetalisDto
                {
                    id = p.id,
                    username = p.username,
                    fullname = p.first_name + " " + p.last_name,
                    mobile_phone = p.mobile_phone,
                    gender = p.gender,
                    birthday = p.birthday,
                    profile_image = p.profile_image,

                    mood_type = lastMood?.mood_type,
                    Mood_created_at = lastMood?.created_at ?? default,

                    session_date = nextSession?.session_date ?? default,
                    has_completed_survey = p.api_patientprofile?.has_completed_survey ?? false
                };
            });

            return result;
        }





        public async Task<IEnumerable<Api_Therapist_ReservedSessionsDto>> GetSessionsByTherapistAsync(long therapistId)
        {
            var sessions = await _unitOfWork.ApiUsers
                .GetSessionsByTherapistIdAsync(therapistId);

            return sessions.Select(s => new Api_Therapist_ReservedSessionsDto
            {
                SessionId = s.session_id,
                SessionDate = s.session_date,
                Status = s.status,
                ProgressLevel = s.progress_level,

                PatientId = s.patient_id, // 👈 المهم

                PatientName = s.patient.first_name + " " + s.patient.last_name,

            });
        }



        public async Task<IEnumerable<ApiModLogDetailsDto>> GetMoodLogsByTherapistId(long therapistId)
        {
            // 1️⃣ استدعاء الريبو زي ما هو
            var moodLogs = await _unitOfWork.ApiUsers
                .GetMoodLogsByTherapistId(therapistId);

            // 2️⃣ تحويل لـ DTO
            return moodLogs.Select(m => new ApiModLogDetailsDto
            {
                MoodType = m.mood_type,
                MoodValue = m.mood_value,
                Note = m.note,
                CreatedAt = m.created_at,

                UserId = m.user_id,
                UserName = m.user.first_name + " " + m.user.last_name
            }).ToList();
        }




        public async Task<TherapistDashboardDto> GetTherapistDashboardAsync(long therapistId)
        {
            var patientsCountTask = await _unitOfWork.ApiUsers
                .GetPatientsCountByTherapistIdAsync(therapistId);

            var earningsTask = await _unitOfWork.ApiUsers
                .GetTherapistTotalEarningsAsync(therapistId);

            var sessionsTask = await _unitOfWork.ApiUsers
                .GetCompletedSessionsCountAsync(therapistId);


            return new TherapistDashboardDto
            {
                PatientsCount = patientsCountTask,
                TotalEarnings = earningsTask,
                CompletedSessionsCount = sessionsTask
            };
        }



        //Get Therapist Payments with Patient Details
        public async Task<TherapistPaymentsResponseDto> GetTherapistPaymentsAsync(long therapistId)
        {
            var user = await _unitOfWork.ApiUsers
                .GetByIdAsync(therapistId);

            if (user == null)
                return null;                                    // To Be Handeled

            var payments = await _unitOfWork.ApiUsers
                .GetTherapistPaymentsAsync(therapistId);

            var mappedPayments = payments.Select(p => new TherapistEarnedPayments
            {
                PaymentId = p.id,
                Amount = p.amount,
                Status = p.status,
                CreatedAt = p.created_at,

                TherapistId = p.therapist_id,

                PatientId = p.patient_id,
                PatientName = $"{p.patient.first_name} {p.patient.last_name}"

            }).ToList();

            return new TherapistPaymentsResponseDto
            {
                TotalEarnings = mappedPayments.Sum(p => p.Amount),
                Payments = mappedPayments
            };
        }



















        public async Task<IEnumerable<ApiUser_MedicineDetailsDto>> GetMedicinesByTherapistAsync(long therapistId)
        {
            var medicines = await _unitOfWork.ApiUsers
                .GetMedicinesByTherapistIdAsync(therapistId);

            return medicines.Select(m => new ApiUser_MedicineDetailsDto
            {
                MedicineId = m.id,
                Name = m.name,
                Dosage = m.dosage,
                ScheduledTime = m.scheduled_time,
                StartDate = m.start_date,
                EndDate = m.end_date,
                IsActive = m.is_active,
                Notes = m.notes,

                PatientId = m.patient_id,
                PatientName = m.patient.first_name + " " + m.patient.last_name,
                PatientEmail = m.patient.email
            });

        }





        public async Task<IEnumerable<ApiTherapistBokkingNotificationDto>> GetTherapistBookingNotificationsAsync(long therapistId)
        {
            var alerts = await _unitOfWork.ApiUsers
                .GetTherapistBookingNotificationsAsync(therapistId);

            return alerts.Select(a => new ApiTherapistBokkingNotificationDto
            {
                alert_id = a.alert_id,
                message = a.message,
                type = a.type,
                user_id = a.user_id,
                FullName = $"{a.user.first_name} {a.user.last_name}"
            });
        }







    }
}
