using AutoMapper;
using Domain.Models;
using Domain.RepositoriesAbstractions;
using Service.Abstraction;
using Shared.ApiBlogPostDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service
{
    public class ApiBlogPostService(IUnitOfWork _unitOfWork, IMapper _mapper) : IApiBlogPostService
    {
        // CREATE
        public async Task<int> CreateBlogPostAsync(ApiBlogPostCreateDto dto)
        {
            var entity = _mapper.Map<api_blogpost>(dto);

            await _unitOfWork.ApiBlogPosts.AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();

            return entity.blog_id;
        }

        // DELETE
        public async Task<bool> DeleteBlogPostAsync(int id)
        {
            var entity = await _unitOfWork.ApiBlogPosts.GetByIdAsync(id);
            if (entity == null) return false;

            _unitOfWork.ApiBlogPosts.Delete(entity);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        // GET ALL
        public async Task<IEnumerable<ApiBlogPostDetailsDto>> GetAllBlogPostsAsync()
        {
            var data = await _unitOfWork.ApiBlogPosts.GetAllAsync();
            return _mapper.Map<IEnumerable<ApiBlogPostDetailsDto>>(data);
        }

        // GET BY ID
        public async Task<ApiBlogPostDetailsDto?> GetBlogPostByIdAsync(int id)
        {
            var entity = await _unitOfWork.ApiBlogPosts.GetByIdAsync(id);
            if (entity == null) return null;

            return _mapper.Map<ApiBlogPostDetailsDto>(entity);
        }

        // UPDATE
        public async Task<int> UpdateBlogPostAsync(ApiBlogPostUpdateDto dto)
        {
            var entity = await _unitOfWork.ApiBlogPosts.GetByIdAsync(dto.blog_id);
            if (entity == null) return 0;

            _mapper.Map(dto, entity);

            _unitOfWork.ApiBlogPosts.Update(entity);
            await _unitOfWork.SaveChangesAsync();

            return entity.blog_id;
        }
    }
}
