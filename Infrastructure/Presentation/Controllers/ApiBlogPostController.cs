using Microsoft.AspNetCore.Mvc;
using Service.Abstraction;
using Shared.ApiBlogPostDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ApiBlogPostController(IApiBlogPostService _blogPostService) : Controller
    {
        // 🔹 Get All
        [HttpGet("GetAll")]
        public async Task<ActionResult<IEnumerable<ApiBlogPostDetailsDto>>> GetAllBlogPosts()
        {
            var posts = await _blogPostService.GetAllBlogPostsAsync();
            return Ok(posts);
        }

        // 🔹 Get By Id
        [HttpGet("GetById/{id}")]
        public async Task<ActionResult<ApiBlogPostDetailsDto>> GetBlogPostById(int id)
        {
            var post = await _blogPostService.GetBlogPostByIdAsync(id);
            if (post == null)
                return NotFound($"User With Id : {id} is Not Found");

            return Ok(post);
        }

        // 🔹 Create
        [HttpPost("Create")]
        public async Task<ActionResult> CreateBlogPost(ApiBlogPostCreateDto dto)
        {
            var result = await _blogPostService.CreateBlogPostAsync(dto);
            if (result == 0)
                return BadRequest();

            return Ok(result);
        }

        // 🔹 Update
        [HttpPut("Update")]
        public async Task<ActionResult> UpdateBlogPost(ApiBlogPostUpdateDto dto)
        {
            var result = await _blogPostService.UpdateBlogPostAsync(dto);
            if (result == 0)
                return NotFound();

            return Ok(result);
        }

        // 🔹 Delete
        [HttpDelete("Delete/{id}")]
        public async Task<ActionResult> DeleteBlogPost(int id)
        {
            var isDeleted = await _blogPostService.DeleteBlogPostAsync(id);
            if (!isDeleted)
                return NotFound();

            return Ok();
        }
    }
}
