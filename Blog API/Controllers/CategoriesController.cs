using Blog_API.Data;
using Blog_API.DTOs;
using Blog_API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Blog_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly AppDbContext _context;
        public CategoriesController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<IActionResult> GetCategory()
        {
            var categories=await _context.Categories.ToListAsync();
            return Ok(categories);
        }
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreateCategory(CategoryDto categoryDto)

        {
            var category = new Category
            {
                Name = categoryDto.Name,
            }; _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            return Ok(category);

        }
        [HttpPost("{categoryId}/posts/{postId}")]
        [Authorize]
public async Task<IActionResult> AddCategory(int categoryId, int postId)
        {
            var category = await _context.Categories
            .Include(c => c.Posts)
            .FirstOrDefaultAsync(c => c.Id == categoryId);

            var post = await _context.Posts.FirstOrDefaultAsync(p => p.Id == postId);

            if (category == null || post == null)
                return NotFound("دسته‌بندی یا پست پیدا نشد.");

            if (!category.Posts.Any(p => p.Id == postId))
            {
                category.Posts.Add(post);
                await _context.SaveChangesAsync();
            }

            return Ok("دسته‌بندی به پست اضافه شد.");

        }

    }
}
