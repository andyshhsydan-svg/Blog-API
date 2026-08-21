using Blog_API.Data;
using Blog_API.DTOs;
using Blog_API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Blog_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PostController : ControllerBase
    {
        private readonly AppDbContext _context;
        public PostController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<IActionResult> GetPosts()
        {
            var posts = await _context.Posts.Include(p => p.Comments).Include(p => p.Categories).ToListAsync();
            return Ok(posts);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPost(int id)
        {
            var post = await _context.Posts.Include(p => p.Categories).Include(p => p.Comments).FirstOrDefaultAsync(p => p.Id == id);
            if (post == null)
            {
                return NotFound();
            }
            else
            {
                return Ok(post);
            }



        }
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreatePost(PostDto postdto)
        {
            var user = User.FindFirst(ClaimTypes.NameIdentifier)!.Value;
            var post = new Post
            {
                Title = postdto.Title,
                Content = postdto.content,
                UserId = user
            };
            _context.Posts.Add(post);
            _context.SaveChanges();
            return Ok(post);


        }
        [HttpPut]
        public async Task<IActionResult> UpdatePost(PostDto postdto, int id)
        {

            var user = User.FindFirst(ClaimTypes.NameIdentifier)!.Value;
            var post = await _context.Posts.FirstOrDefaultAsync(p => p.Id == id);
            if (post == null)
            {
                return NotFound();
            }
            if (post.UserId != user) { return Forbid(); }
            post.Title = postdto.Title;
            post.Content = postdto.content;
            await _context.SaveChangesAsync();
            return Ok(post);

        }
        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> DeletePost(int id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)!.Value;
            var post = await _context.Posts.FirstOrDefaultAsync(p => p.Id == id);

            if (post == null)
                return NotFound();

            if (post.UserId != userId)
                return Forbid();

            _context.Posts.Remove(post);
            await _context.SaveChangesAsync();

            return Ok("حذف شد.");
        }
    }
}
