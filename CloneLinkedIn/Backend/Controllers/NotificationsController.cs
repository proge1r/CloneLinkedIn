using CloneLinkedIn.Data;
using CloneLinkedIn.Models;
using CloneLinkedIn.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CloneLinkedIn.Controllers
{
    [Authorize]
    public class NotificationsController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;

        public NotificationsController(
            UserManager<ApplicationUser> userManager,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string category = "All")
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var validCategories = new[] { "All", "Jobs", "Posts", "Mentions" };
            var normalizedCategory = validCategories.FirstOrDefault(c =>
                string.Equals(c, category, StringComparison.OrdinalIgnoreCase)) ?? "All";

            var query = _context.Notifications
                .Where(n => n.UserId == currentUser.Id);

            var unreadCount = await query.CountAsync(n => !n.IsRead);

            if (normalizedCategory != "All")
            {
                query = query.Where(n => n.Category == normalizedCategory);
            }

            var list = await query
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();

            var items = list.Select(n => new NotificationItemViewModel
            {
                Id = n.Id,
                ActorName = n.ActorName,
                ActorAvatarUrl = n.ActorAvatarUrl,
                Category = n.Category,
                Text = n.Text,
                LinkUrl = string.IsNullOrWhiteSpace(n.LinkUrl) ? "/Feed" : n.LinkUrl,
                IsRead = n.IsRead,
                TimeAgo = FormatTimeAgo(n.CreatedAt)
            }).ToList();

            var model = new NotificationsIndexViewModel
            {
                ActiveCategory = normalizedCategory,
                UnreadCount = unreadCount,
                Notifications = items
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkRead(int id)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return Unauthorized();
            }

            var notification = await _context.Notifications
                .FirstOrDefaultAsync(n => n.Id == id && n.UserId == currentUser.Id);

            if (notification != null && !notification.IsRead)
            {
                notification.IsRead = true;
                await _context.SaveChangesAsync();
            }

            var unreadCount = await _context.Notifications
                .CountAsync(n => n.UserId == currentUser.Id && !n.IsRead);

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(new { marked = true, unreadCount });
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAllRead()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return Unauthorized();
            }

            var unreadItems = await _context.Notifications
                .Where(n => n.UserId == currentUser.Id && !n.IsRead)
                .ToListAsync();

            if (unreadItems.Any())
            {
                foreach (var item in unreadItems)
                {
                    item.IsRead = true;
                }
                await _context.SaveChangesAsync();
            }

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(new { markedAll = true, unreadCount = 0 });
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return Unauthorized();
            }

            var notification = await _context.Notifications
                .FirstOrDefaultAsync(n => n.Id == id && n.UserId == currentUser.Id);

            if (notification != null)
            {
                _context.Notifications.Remove(notification);
                await _context.SaveChangesAsync();
            }

            var unreadCount = await _context.Notifications
                .CountAsync(n => n.UserId == currentUser.Id && !n.IsRead);

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(new { deleted = true, unreadCount });
            }

            return RedirectToAction(nameof(Index));
        }

        private static string FormatTimeAgo(DateTime createdAt)
        {
            var span = DateTime.UtcNow - createdAt;
            if (span.TotalMinutes < 1) return "Just now";
            if (span.TotalMinutes < 60) return $"{(int)span.TotalMinutes}m";
            if (span.TotalHours < 24) return $"{(int)span.TotalHours}h";
            if (span.TotalDays < 7) return $"{(int)span.TotalDays}d";
            return $"{(int)(span.TotalDays / 7)}w";
        }
    }
}