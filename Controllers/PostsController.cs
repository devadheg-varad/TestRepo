using System.Security.Claims;
using FacebookClone.Data;
using FacebookClone.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FacebookClone.Controllers
{
    [Authorize]
    public class PostsController : Controller
    {
        private readonly ApplicationDbContext _context;
        public PostsController(ApplicationDbContext context) => _context = context;

        private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        private IActionResult BackToReferer()
        {
            var referer = Request.Headers["Referer"].ToString();
            return Redirect(string.IsNullOrEmpty(referer) ? "/" : referer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string content, string? imageUrl)
        {
            if (!string.IsNullOrWhiteSpace(content))
            {
                _context.Posts.Add(new Post
                {
                    UserId = CurrentUserId,
                    Content = content.Trim(),
                    ImageUrl = string.IsNullOrWhiteSpace(imageUrl) ? null : imageUrl.Trim()
                });
                await _context.SaveChangesAsync();
            }
            return BackToReferer();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var post = await _context.Posts.FindAsync(id);
            if (post != null && post.UserId == CurrentUserId)
            {
                _context.Posts.Remove(post);
                await _context.SaveChangesAsync();
            }
            return BackToReferer();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleLike(int postId)
        {
            var existing = await _context.Likes
                .FirstOrDefaultAsync(l => l.PostId == postId && l.UserId == CurrentUserId);

            bool nowLiked;
            if (existing != null)
            {
                _context.Likes.Remove(existing);
                nowLiked = false;
            }
            else
            {
                _context.Likes.Add(new Like { PostId = postId, UserId = CurrentUserId });
                nowLiked = true;
            }
            await _context.SaveChangesAsync();

            var count = await _context.Likes.CountAsync(l => l.PostId == postId);
            return Json(new { liked = nowLiked, count });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddComment(int postId, string content)
        {
            if (!string.IsNullOrWhiteSpace(content))
            {
                _context.Comments.Add(new Comment
                {
                    PostId = postId,
                    UserId = CurrentUserId,
                    Content = content.Trim()
                });
                await _context.SaveChangesAsync();
            }
            return BackToReferer();
        }
    }
}
