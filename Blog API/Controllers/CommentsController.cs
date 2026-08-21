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
    public class CommentsController : ControllerBase
    {
        private readonly AppDbContext appDbContext;
        public CommentsController(AppDbContext appDbContext)
        {
            this.appDbContext = appDbContext;
        }
    
    [HttpPost]
        [Authorize]
        public async Task<IActionResult> AddComments(int postId, CommentDto dto)
        {
            var postEsists = await appDbContext.Posts.AnyAsync(p => p.Id == postId);
            if (!postEsists)
                return NotFound("پستی با این آیدی وجود نداره.");
            var userid = User.FindFirst(ClaimTypes.NameIdentifier)!.Value;
            var comment = new Comment
            {
                Text = dto.Text,
                PostId = postId,
                UserId = userid
            };

            appDbContext.Comments.Add(comment);
            await appDbContext.SaveChangesAsync();

            return Ok(comment);
        }
        [HttpDelete("{commentId}")]
        [Authorize]
        public async Task<IActionResult> DeleteComment(int postId, int commentId)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)!.Value;
            var comment = await appDbContext.Comments.FirstOrDefaultAsync(c => c.Id == commentId && c.PostId == postId);

            if (comment == null)
                return NotFound();

            if (comment.UserId != userId)
                return Forbid();

            appDbContext.Comments.Remove(comment);
            await appDbContext.SaveChangesAsync();

            return Ok("کامنت حذف شد.");
        }
    }
}