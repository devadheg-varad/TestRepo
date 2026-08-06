using System.Security.Claims;
using FacebookClone.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FacebookClone.Models;

namespace FacebookClone.Controllers
{
    [Authorize]
    public class MessagesController : Controller
    {
        private readonly ApplicationDbContext _context;
        public MessagesController(ApplicationDbContext context) => _context = context;

        private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        public async Task<IActionResult> Index()
        {
            var userId = CurrentUserId;

            var messages = await _context.Messages
                .Where(m => m.SenderId == userId || m.ReceiverId == userId)
                .Include(m => m.Sender)
                .Include(m => m.Receiver)
                .OrderByDescending(m => m.SentAt)
                .ToListAsync();

            var conversations = messages
                .GroupBy(m => m.SenderId == userId ? m.ReceiverId : m.SenderId)
                .Select(g => new
                {
                    Partner = g.First().SenderId == userId ? g.First().Receiver : g.First().Sender,
                    LastMessage = g.First(),
                    UnreadCount = g.Count(m => m.ReceiverId == userId && !m.IsRead)
                })
                .ToList();

            ViewBag.Conversations = conversations;
            return View();
        }

        public async Task<IActionResult> Conversation(string userId)
        {
            var currentUserId = CurrentUserId;

            var partner = await _context.Users.FindAsync(userId);
            if (partner == null) return NotFound();

            var messages = await _context.Messages
                .Where(m => (m.SenderId == currentUserId && m.ReceiverId == userId) ||
                            (m.SenderId == userId && m.ReceiverId == currentUserId))
                .OrderBy(m => m.SentAt)
                .ToListAsync();

            var unread = messages.Where(m => m.ReceiverId == currentUserId && !m.IsRead).ToList();
            if (unread.Count > 0)
            {
                foreach (var m in unread) m.IsRead = true;
                await _context.SaveChangesAsync();
            }

            ViewBag.Partner = partner;
            return View(messages);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Send(string receiverId, string content)
        {
            if (!string.IsNullOrWhiteSpace(content))
            {
                _context.Messages.Add(new Message
                {
                    SenderId = CurrentUserId,
                    ReceiverId = receiverId,
                    Content = content.Trim()
                });
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Conversation), new { userId = receiverId });
        }
    }
}
