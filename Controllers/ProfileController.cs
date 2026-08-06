using System.Security.Claims;
using FacebookClone.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FacebookClone.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly ApplicationDbContext _context;
        public ProfileController(ApplicationDbContext context) => _context = context;

        private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        public async Task<IActionResult> Index(string? id)
        {
            var profileId = id ?? CurrentUserId;
            var user = await _context.Users.FindAsync(profileId);
            if (user == null) return NotFound();

            var posts = await _context.Posts
                .Include(p => p.Comments).ThenInclude(c => c.User)
                .Include(p => p.Likes)
                .Where(p => p.UserId == profileId)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            var friendship = await _context.Friendships.FirstOrDefaultAsync(f =>
                (f.RequesterId == CurrentUserId && f.AddresseeId == profileId) ||
                (f.RequesterId == profileId && f.AddresseeId == CurrentUserId));

            ViewBag.Posts = posts;
            ViewBag.IsOwnProfile = profileId == CurrentUserId;
            ViewBag.Friendship = friendship;
            ViewBag.CurrentUserId = CurrentUserId;
            return View(user);
        }

        public async Task<IActionResult> Edit()
        {
            var user = await _context.Users.FindAsync(CurrentUserId);
            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string displayName, string? bio, string? profilePictureUrl)
        {
            var user = await _context.Users.FindAsync(CurrentUserId);
            if (user != null)
            {
                user.DisplayName = string.IsNullOrWhiteSpace(displayName) ? user.DisplayName : displayName.Trim();
                user.Bio = string.IsNullOrWhiteSpace(bio) ? null : bio.Trim();
                user.ProfilePictureUrl = string.IsNullOrWhiteSpace(profilePictureUrl) ? null : profilePictureUrl.Trim();
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
