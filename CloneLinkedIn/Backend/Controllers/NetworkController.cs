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
    public class NetworkController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;

        public NetworkController(
            UserManager<ApplicationUser> userManager,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string tab = "grow")
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var normalizedTab = tab?.ToLower() == "catchup" ? "catchup" : "grow";

            var allUserConnections = await _context.Connections
                .Include(c => c.Requester)
                .Include(c => c.Addressee)
                .Where(c => c.RequesterId == currentUser.Id || c.AddresseeId == currentUser.Id)
                .ToListAsync();

            var acceptedConnections = allUserConnections
                .Where(c => c.Status == "Accepted")
                .ToList();

            var connectedUserIds = acceptedConnections
                .Select(c => c.RequesterId == currentUser.Id ? c.AddresseeId : c.RequesterId)
                .ToHashSet();

            var incomingPending = allUserConnections
                .Where(c => c.Status == "Pending" && c.AddresseeId == currentUser.Id)
                .OrderByDescending(c => c.CreatedAt)
                .ToList();

            var incomingRequesterIds = incomingPending
                .Select(c => c.RequesterId)
                .ToHashSet();

            var outgoingPendingIds = allUserConnections
                .Where(c => c.Status == "Pending" && c.RequesterId == currentUser.Id)
                .Select(c => c.AddresseeId)
                .ToHashSet();

            var invitations = incomingPending.Select((c, idx) => new NetworkInvitationViewModel
            {
                ConnectionId = c.Id,
                RequesterId = c.RequesterId,
                FullName = c.Requester != null ? $"{c.Requester.FirstName} {c.Requester.LastName}" : "LinkedIn Member",
                Headline = c.Requester?.Headline ?? "--",
                AvatarUrl = c.Requester?.AvatarUrl ?? "https://ui-avatars.com/api/?name=Member&background=0A66C2&color=fff",
                ProfileSlug = c.Requester?.ProfileSlug ?? string.Empty,
                MutualConnectionsCount = (idx + 2) * 3,
                TimeAgo = FormatTimeAgo(c.CreatedAt)
            }).ToList();

            var otherUsers = await _context.Users
                .Where(u => u.Id != currentUser.Id && u.Email != "team@linkedin.com")
                .OrderBy(u => u.CreatedAt)
                .ToListAsync();

            var peopleSuggestions = otherUsers
                .Where(u => !connectedUserIds.Contains(u.Id) && !incomingRequesterIds.Contains(u.Id))
                .Select((u, idx) => new NetworkPersonSuggestionViewModel
                {
                    UserId = u.Id,
                    FullName = $"{u.FirstName} {u.LastName}",
                    Headline = u.Headline,
                    AvatarUrl = u.AvatarUrl,
                    BannerUrl = u.BannerUrl,
                    ProfileSlug = u.ProfileSlug,
                    MutualConnectionsCount = (idx + 1) * 4 + 2,
                    ConnectionStatus = outgoingPendingIds.Contains(u.Id) ? "Pending" : "None"
                })
                .ToList();

            var followedCompanyIds = await _context.CompanyFollows
                .Where(cf => cf.UserId == currentUser.Id)
                .Select(cf => cf.CompanyId)
                .ToListAsync();

            var companies = await _context.Companies
                .OrderByDescending(c => c.FollowersCount)
                .ToListAsync();

            var companySuggestions = companies.Select(c => new NetworkCompanySuggestionViewModel
            {
                CompanyId = c.Id,
                Name = c.Name,
                Industry = c.Industry,
                Tagline = c.Tagline,
                LogoUrl = c.LogoUrl,
                FollowersCount = c.FollowersCount,
                IsFollowing = followedCompanyIds.Contains(c.Id)
            }).ToList();

            var catchUpUsers = otherUsers.Take(4).ToList();
            var catchUpEvents = new List<NetworkCatchUpEventViewModel>();
            for (int i = 0; i < catchUpUsers.Count; i++)
            {
                var person = catchUpUsers[i];
                var category = i % 3 == 0 ? "Job changes" : (i % 3 == 1 ? "Work anniversaries" : "Birthdays");
                var eventText = category == "Job changes"
                    ? $"Started a new position as {person.Headline}"
                    : (category == "Work anniversaries"
                        ? $"Celebrating 2 years at {person.UniversityOrCompany ?? "their company"}"
                        : $"Celebrating a birthday today");
                var defaultMsg = category == "Job changes"
                    ? $"Congrats on the new role, {person.FirstName}!"
                    : (category == "Work anniversaries"
                        ? $"Happy work anniversary, {person.FirstName}!"
                        : $"Happy birthday, {person.FirstName}! Wishing you all the best.");

                catchUpEvents.Add(new NetworkCatchUpEventViewModel
                {
                    UserId = person.Id,
                    FullName = $"{person.FirstName} {person.LastName}",
                    Headline = person.Headline,
                    AvatarUrl = person.AvatarUrl,
                    ProfileSlug = person.ProfileSlug,
                    Category = category,
                    EventText = eventText,
                    DefaultMessage = defaultMsg,
                    TimeAgo = $"{i + 2}h"
                });
            }

            var model = new NetworkIndexViewModel
            {
                ActiveTab = normalizedTab,
                ConnectionsCount = acceptedConnections.Count,
                FollowingCompaniesCount = followedCompanyIds.Count,
                Invitations = invitations,
                PeopleSuggestions = peopleSuggestions,
                CompanySuggestions = companySuggestions,
                CatchUpEvents = catchUpEvents
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AcceptInvitation(int connectionId)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return Unauthorized();
            }

            var connection = await _context.Connections
                .FirstOrDefaultAsync(c => c.Id == connectionId && c.AddresseeId == currentUser.Id && c.Status == "Pending");

            if (connection == null)
            {
                return NotFound();
            }

            connection.Status = "Accepted";

            _context.Notifications.Add(new Notification
            {
                UserId = connection.RequesterId,
                ActorName = $"{currentUser.FirstName} {currentUser.LastName}",
                ActorAvatarUrl = currentUser.AvatarUrl,
                Category = "All",
                Text = $"{currentUser.FirstName} {currentUser.LastName} accepted your invitation to connect.",
                LinkUrl = $"/Profile?slug={currentUser.ProfileSlug}",
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();

            var connectionsCount = await _context.Connections
                .CountAsync(c => (c.RequesterId == currentUser.Id || c.AddresseeId == currentUser.Id) && c.Status == "Accepted");

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(new { accepted = true, connectionsCount });
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> IgnoreInvitation(int connectionId)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return Unauthorized();
            }

            var connection = await _context.Connections
                .FirstOrDefaultAsync(c => c.Id == connectionId && c.AddresseeId == currentUser.Id && c.Status == "Pending");

            if (connection != null)
            {
                _context.Connections.Remove(connection);
                await _context.SaveChangesAsync();
            }

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(new { ignored = true });
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleConnect(string targetUserId)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return Unauthorized();
            }

            if (string.IsNullOrWhiteSpace(targetUserId) || targetUserId == currentUser.Id)
            {
                return BadRequest();
            }

            var existing = await _context.Connections.FirstOrDefaultAsync(c =>
                (c.RequesterId == currentUser.Id && c.AddresseeId == targetUserId) ||
                (c.RequesterId == targetUserId && c.AddresseeId == currentUser.Id));

            string status;
            if (existing != null)
            {
                if (existing.Status == "Pending" && existing.RequesterId == currentUser.Id)
                {
                    _context.Connections.Remove(existing);
                    status = "None";
                }
                else
                {
                    status = existing.Status;
                }
            }
            else
            {
                _context.Connections.Add(new Connection
                {
                    RequesterId = currentUser.Id,
                    AddresseeId = targetUserId,
                    Status = "Pending",
                    CreatedAt = DateTime.UtcNow
                });

                _context.Notifications.Add(new Notification
                {
                    UserId = targetUserId,
                    ActorName = $"{currentUser.FirstName} {currentUser.LastName}",
                    ActorAvatarUrl = currentUser.AvatarUrl,
                    Category = "All",
                    Text = $"{currentUser.FirstName} {currentUser.LastName} sent you a connection request.",
                    LinkUrl = "/Network",
                    IsRead = false,
                    CreatedAt = DateTime.UtcNow
                });

                status = "Pending";
            }

            await _context.SaveChangesAsync();

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(new { status });
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleFollowCompany(int companyId)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return Unauthorized();
            }

            var company = await _context.Companies.FirstOrDefaultAsync(c => c.Id == companyId);
            if (company == null)
            {
                return NotFound();
            }

            var existing = await _context.CompanyFollows
                .FirstOrDefaultAsync(cf => cf.UserId == currentUser.Id && cf.CompanyId == companyId);

            bool following;
            if (existing != null)
            {
                _context.CompanyFollows.Remove(existing);
                company.FollowersCount = Math.Max(0, company.FollowersCount - 1);
                following = false;
            }
            else
            {
                _context.CompanyFollows.Add(new CompanyFollow
                {
                    UserId = currentUser.Id,
                    CompanyId = companyId
                });
                company.FollowersCount += 1;
                following = true;
            }

            await _context.SaveChangesAsync();

            var followingCount = await _context.CompanyFollows.CountAsync(cf => cf.UserId == currentUser.Id);

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(new { following, followersCount = company.FollowersCount, followingCount });
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SendCongrats(string targetUserId, string message)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return Unauthorized();
            }

            var trimmed = (message ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(targetUserId) || string.IsNullOrEmpty(trimmed))
            {
                return BadRequest();
            }

            _context.ChatMessages.Add(new ChatMessage
            {
                SenderId = currentUser.Id,
                ReceiverId = targetUserId,
                Text = trimmed,
                IsRead = false,
                IsSystem = false,
                SentAt = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(new { sent = true });
            }

            return RedirectToAction(nameof(Index), new { tab = "catchup" });
        }

        private static string FormatTimeAgo(DateTime createdAt)
        {
            var span = DateTime.UtcNow - createdAt;
            if (span.TotalMinutes < 1) return "Just now";
            if (span.TotalMinutes < 60) return $"{(int)span.TotalMinutes}m ago";
            if (span.TotalHours < 24) return $"{(int)span.TotalHours}h ago";
            return $"{(int)span.TotalDays}d ago";
        }
    }
}