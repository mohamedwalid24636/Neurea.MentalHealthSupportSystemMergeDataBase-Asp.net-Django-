using AutoMapper;
using Domain.Models;
using Domain.RepositoriesAbstractions;
using Service.Abstraction;
using Shared.SsseionDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service
{
        public class ApiSessionService : IApiSessionService
        {
            private readonly IApiSessionRepository _repository;
            private readonly IMapper _mapper;

            public ApiSessionService(IApiSessionRepository repository, IMapper mapper)
            {
                _repository = repository;
                _mapper = mapper;
            }

            // CREATE
            public async Task<int> CreateSessionAsync(CreateApiSessionDto dto)
            {
                var entity = _mapper.Map<api_session>(dto);
                entity.created_at = DateTimeOffset.UtcNow;

                await _repository.AddAsync(entity);
                await _repository.SaveChangesAsync();

                return entity.session_id;
            }

            // DELETE
            public async Task<bool> DeleteSessionAsync(int id)
            {
                var entity = await _repository.GetByIdAsync(id);
                if (entity == null) return false;

                _repository.Delete(entity);
                await _repository.SaveChangesAsync();

                return true;
            }

            // GET ALL
            public async Task<IEnumerable<ApiSessionDetailsDto>> GetAllSessionsAsync()
            {
                var data = await _repository.GetAllAsync();
                return _mapper.Map<IEnumerable<ApiSessionDetailsDto>>(data);
            }

            // GET BY ID
            public async Task<ApiSessionDetailsDto> GetSessionByIdAsync(int id)
            {
                var entity = await _repository.GetByIdAsync(id);
                if (entity == null) return null;

                return _mapper.Map<ApiSessionDetailsDto>(entity);
            }

            // UPDATE
            public async Task<int> UpdateSessionAsync(UpdateApiSessionDto dto)
            {
                var entity = await _repository.GetByIdAsync(dto.session_id);
                if (entity == null) return 0;

                _mapper.Map(dto, entity); // أهم سطر هنا 🔥

                _repository.Update(entity);
                await _repository.SaveChangesAsync();

                return entity.session_id;
            }




        public async Task<bool> ChangeSessionStatusAsync(int sessionId, string status)
        {
            var session = await _repository.GetByIdAsync(sessionId);

            if (session == null)
                return false;

            session.status = status;

            _repository.Update(session);
            await _repository.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ChangeAttendanceAsync(int sessionId, bool attendance)
        {
            var session = await _repository.GetByIdAsync(sessionId);

            if (session == null)
                return false;

            session.attendance = attendance;

            _repository.Update(session);
            await _repository.SaveChangesAsync();

            return true;
        }


        public async Task<bool> ChangeSessionReportAsync(int sessionId, string report)
        {
            var session = await _repository.GetByIdAsync(sessionId);

            if (session == null)
                return false;

            session.report = report;

            _repository.Update(session);
            await _repository.SaveChangesAsync();

            return true;
        }
    }
    



}
