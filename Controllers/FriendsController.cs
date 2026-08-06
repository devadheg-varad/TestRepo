using System.Security.Claims;
using FacebookClone.Data;
using FacebookClone.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FacebookClone.Controllers
{
    [Authorize]
    public class FriendsController : Controller
    {
        private readonly ApplicationDbContext _context;
        public FriendsController(ApplicationDbContext context) => _context = context;

        private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        public async Task<IActionResult> Index(string? search)
        {
            var userId = CurrentUserId;

            var friendships = await _context.Friendships
                .Include(f => f.Requester)
                .Include(f => f.Addressee)
                .Where(f => f.RequesterId == userId || f.AddresseeId == userId)
                .ToListAsync();

            ViewBag.Friends = friendships
                .Where(f => f.Status == FriendshipStatus.Accepted)
                .Select(f => f.RequesterId == userId ? f.Addressee : f.Requester)
                .ToList();

            ViewBag.PendingIncoming = friendships
                .Where(f => f.Status == FriendshipStatus.Pending && f.AddresseeId == userId)
                .ToList();

            ViewBag.PendingOutgoing = friendships
                .Where(f => f.Status == FriendshipStatus.Pending && f.RequesterId == userId)
                .ToList();

            var connectedIds = friendships
                .Select(f => f.RequesterId == userId ? f.AddresseeId : f.RequesterId)
                .Append(userId)
                .ToList();

            var query = _context.Users.Where(u => !connectedIds.Contains(u.Id));
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(u => u.DisplayName.Contains(search) || u.Email!.Contains(search));
            }
            ViewBag.Suggestions = await query.Take(20).ToListAsync();
            ViewBag.Search = search;

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SendRequest(string addresseeId)
        {
            var userId = CurrentUserId;
            if (addresseeId != userId)
            {
                var exists = await _context.Friendships.AnyAsync(f =>
                    (f.RequesterId == userId && f.AddresseeId == addresseeId) ||
                    (f.RequesterId == addresseeId && f.AddresseeId == userId));

                if (!exists)
                {
                    _context.Friendships.Add(new Friendship
                    {
                        RequesterId = userId,
                        AddresseeId = addresseeId,
                        Status = FriendshipStatus.Pending
                    });
                    await _context.SaveChangesAsync();
                }
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Respond(int friendshipId, bool accept)
        {
            var friendship = await _context.Friendships.FindAsync(friendshipId);
            if (friendship != null && friendship.AddresseeId == CurrentUserId)
            {
                friendship.Status = accept ? FriendshipStatus.Accepted : FriendshipStatus.Declined;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove(int friendshipId)
        {
            var userId = CurrentUserId;
            var friendship = await _context.Friendships.FindAsync(friendshipId);
            if (friendship != null && (friendship.RequesterId == userId || friendship.AddresseeId == userId))
            {
                _context.Friendships.Remove(friendship);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
