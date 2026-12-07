using CloneLinkedIn.Data;
using CloneLinkedIn.Hubs;
using CloneLinkedIn.Models;
using CloneLinkedIn.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace CloneLinkedIn.Controllers
{
    [Authorize]
    public class MessagingController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;
        private readonly IServiceProvider _serviceProvider;

        public MessagingController(
            UserManager<ApplicationUser> userManager,
            ApplicationDbContext context,
            IServiceProvider serviceProvider)
        {
            _userManager = userManager;
            _context = context;
            _serviceProvider = serviceProvider;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? userId = null, string? q = null, string filter = "all")
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var normalizedFilter = filter?.ToLower() == "unread" ? "unread" : "all";

            var allUsers = await _context.Users
                .Where(u => u.Id != currentUser.Id)
                .OrderBy(u => u.CreatedAt)
                .ToListAsync();

            var allUserMessages = await _context.ChatMessages
                .Where(m => m.SenderId == currentUser.Id || m.ReceiverId == currentUser.Id)
                .OrderBy(m => m.SentAt)
                .ToListAsync();

            var threads = new List<ChatThreadSummaryViewModel>();
            foreach (var person in allUsers)
            {
                var dialogMessages = allUserMessages
                    .Where(m => (m.SenderId == currentUser.Id && m.ReceiverId == person.Id) ||
                                (m.SenderId == person.Id && m.ReceiverId == currentUser.Id))
                    .ToList();

                var lastMsg = dialogMessages.LastOrDefault();
                var unread = dialogMessages.Count(m => m.ReceiverId == currentUser.Id && !m.IsRead);

                var snippet = lastMsg == null
                    ? $"Start a conversation with {person.FirstName}"
                    : (lastMsg.SenderId == currentUser.Id ? $"You: {lastMsg.Text}" : lastMsg.Text);

                threads.Add(new ChatThreadSummaryViewModel
                {
                    UserId = person.Id,
                    FullName = $"{person.FirstName} {person.LastName}",
                    Headline = person.Headline,
                    AvatarUrl = person.AvatarUrl,
                    ProfileSlug = person.ProfileSlug,
                    LastMessageText = snippet,
                    LastMessageTime = lastMsg != null ? FormatShortDate(lastMsg.SentAt) : string.Empty,
                    LastActivityAt = lastMsg?.SentAt ?? person.CreatedAt,
                    UnreadCount = unread,
                    IsOnline = person.Email != "team@linkedin.com"
                });
            }

            threads = threads
                .OrderByDescending(t => t.UnreadCount > 0)
                .ThenByDescending(t => t.LastActivityAt)
                .ToList();

            if (!string.IsNullOrWhiteSpace(q))
            {
                var term = q.Trim().ToLower();
                threads = threads
                    .Where(t => t.FullName.ToLower().Contains(term) || t.LastMessageText.ToLower().Contains(term))
                    .ToList();
            }

            if (normalizedFilter == "unread")
            {
                threads = threads.Where(t => t.UnreadCount > 0).ToList();
            }

            var selectedPerson = !string.IsNullOrWhiteSpace(userId)
                ? allUsers.FirstOrDefault(u => u.Id == userId)
                : null;

            if (selectedPerson == null && threads.Any())
            {
                var firstThreadId = threads.First().UserId;
                selectedPerson = allUsers.FirstOrDefault(u => u.Id == firstThreadId);
            }

            if (selectedPerson == null)
            {
                selectedPerson = allUsers.FirstOrDefault();
            }

            var messageItems = new List<ChatMessageItemViewModel>();
            if (selectedPerson != null)
            {
                var unreadToMark = allUserMessages
                    .Where(m => m.SenderId == selectedPerson.Id && m.ReceiverId == currentUser.Id && !m.IsRead)
                    .ToList();

                if (unreadToMark.Any())
                {
                    foreach (var item in unreadToMark)
                    {
                        item.IsRead = true;
                    }
                    await _context.SaveChangesAsync();

                    var activeThread = threads.FirstOrDefault(t => t.UserId == selectedPerson.Id);
                    if (activeThread != null)
                    {
                        activeThread.UnreadCount = 0;
                    }
                }

                var selectedDialog = allUserMessages
                    .Where(m => (m.SenderId == currentUser.Id && m.ReceiverId == selectedPerson.Id) ||
                                (m.SenderId == selectedPerson.Id && m.ReceiverId == currentUser.Id))
                    .OrderBy(m => m.SentAt)
                    .ToList();

                messageItems = selectedDialog.Select(m =>
                {
                    var isMine = m.SenderId == currentUser.Id;
                    return new ChatMessageItemViewModel
                    {
                        Id = m.Id,
                        SenderId = m.SenderId,
                        SenderName = isMine ? $"{currentUser.FirstName} {currentUser.LastName}" : $"{selectedPerson.FirstName} {selectedPerson.LastName}",
                        SenderAvatarUrl = isMine ? currentUser.AvatarUrl : selectedPerson.AvatarUrl,
                        Text = m.Text,
                        SentTime = m.SentAt.ToLocalTime().ToString("h:mm tt"),
                        DateLabel = m.SentAt.Date == DateTime.UtcNow.Date ? "TODAY" : m.SentAt.ToString("MMM d").ToUpper(),
                        IsMine = isMine,
                        IsSystem = m.IsSystem
                    };
                }).ToList();
            }

            var model = new MessagingIndexViewModel
            {
                CurrentUserId = currentUser.Id,
                CurrentUserName = $"{currentUser.FirstName} {currentUser.LastName}",
                CurrentUserAvatarUrl = currentUser.AvatarUrl,
                SearchQuery = q ?? string.Empty,
                Filter = normalizedFilter,
                SelectedUserId = selectedPerson?.Id ?? string.Empty,
                SelectedUserFullName = selectedPerson != null ? $"{selectedPerson.FirstName} {selectedPerson.LastName}" : "Messaging",
                SelectedUserHeadline = selectedPerson?.Headline ?? string.Empty,
                SelectedUserAvatarUrl = selectedPerson?.AvatarUrl ?? string.Empty,
                SelectedUserProfileSlug = selectedPerson?.ProfileSlug ?? string.Empty,
                Threads = threads,
                Messages = messageItems
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SendMessage(string receiverId, string text)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return Unauthorized();
            }

            var trimmed = (text ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(receiverId) || string.IsNullOrEmpty(trimmed))
            {
                return BadRequest();
            }

            var receiver = await _userManager.FindByIdAsync(receiverId);
            if (receiver == null)
            {
                return NotFound();
            }

            var msg = new ChatMessage
            {
                SenderId = currentUser.Id,
                ReceiverId = receiver.Id,
                Text = trimmed,
                IsRead = false,
                IsSystem = false,
                SentAt = DateTime.UtcNow
            };

            _context.ChatMessages.Add(msg);
            await _context.SaveChangesAsync();

            var payload = new
            {
                id = msg.Id,
                senderId = currentUser.Id,
                receiverId = receiver.Id,
                senderName = $"{currentUser.FirstName} {currentUser.LastName}",
                senderAvatarUrl = currentUser.AvatarUrl,
                text = msg.Text,
                sentTime = msg.SentAt.ToLocalTime().ToString("h:mm tt"),
                isSystem = false
            };

            var hubContext = _serviceProvider.GetService<IHubContext<ChatHub>>();
            if (hubContext != null)
            {
                var roomName = ChatHub.GetRoomName(currentUser.Id, receiver.Id);
                await hubContext.Clients.Group(roomName).SendAsync("ReceiveMessage", payload);
            }

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(payload);
            }

            return RedirectToAction(nameof(Index), new { userId = receiver.Id });
        }

        private static string FormatShortDate(DateTime dateUtc)
        {
            if (dateUtc.Date == DateTime.UtcNow.Date)
            {
                return dateUtc.ToLocalTime().ToString("h:mm tt");
            }
            return dateUtc.ToString("MMM d");
        }
    }
}