using Shared.ApiBlogPostDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.Abstraction
{
    public interface IApiBlogPostService
    {
        Task<int> CreateBlogPostAsync(ApiBlogPostCreateDto dto);
        Task<bool> DeleteBlogPostAsync(int id);
        Task<IEnumerable<ApiBlogPostDetailsDto>> GetAllBlogPostsAsync();
        Task<ApiBlogPostDetailsDto?> GetBlogPostByIdAsync(int id);
        Task<int> UpdateBlogPostAsync(ApiBlogPostUpdateDto dto);
    }
}
