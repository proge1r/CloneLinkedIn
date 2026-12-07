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
    public class ProfileController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public ProfileController(
            UserManager<ApplicationUser> userManager,
            ApplicationDbContext context,
            IWebHostEnvironment environment)
        {
            _userManager = userManager;
            _context = context;
            _environment = environment;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? slug = null, string? userId = null)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return RedirectToAction("Login", "Account");
            }

            ApplicationUser? targetUser = null;
            if (!string.IsNullOrWhiteSpace(slug))
            {
                targetUser = await _context.Users.FirstOrDefaultAsync(u => u.ProfileSlug == slug);
            }
            else if (!string.IsNullOrWhiteSpace(userId))
            {
                targetUser = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
            }

            targetUser ??= currentUser;
            var isOwnProfile = targetUser.Id == currentUser.Id;

            var connectionsCount = await _context.Connections
                .CountAsync(c => (c.RequesterId == targetUser.Id || c.AddresseeId == targetUser.Id) && c.Status == "Accepted");

            var followingCount = await _context.CompanyFollows
                .CountAsync(cf => cf.UserId == targetUser.Id);

            var connectionStatus = "None";
            if (!isOwnProfile)
            {
                var existingConn = await _context.Connections.FirstOrDefaultAsync(c =>
                    (c.RequesterId == currentUser.Id && c.AddresseeId == targetUser.Id) ||
                    (c.RequesterId == targetUser.Id && c.AddresseeId == currentUser.Id));

                if (existingConn != null)
                {
                    connectionStatus = existingConn.Status;
                }
            }

            var userPosts = await _context.Posts
                .Include(p => p.Likes)
                .Include(p => p.Comments)
                .Where(p => p.AuthorId == targetUser.Id)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            var fullName = $"{targetUser.FirstName} {targetUser.LastName}".Trim();

            var model = new ProfileIndexViewModel
            {
                UserId = targetUser.Id,
                FirstName = targetUser.FirstName,
                LastName = targetUser.LastName,
                FullName = fullName,
                Headline = targetUser.Headline,
                Location = targetUser.Location,
                Industry = targetUser.Industry,
                About = targetUser.About,
                IsStudent = targetUser.IsStudent,
                UniversityOrCompany = targetUser.UniversityOrCompany,
                Specialty = targetUser.Specialty,
                StartYear = targetUser.StartYear,
                AvatarUrl = targetUser.AvatarUrl,
                BannerUrl = targetUser.BannerUrl,
                ProfileSlug = targetUser.ProfileSlug,
                IsOpenToWork = targetUser.IsOpenToWork,
                IsOwnProfile = isOwnProfile,
                ConnectionStatus = connectionStatus,
                ConnectionsCount = connectionsCount,
                FollowingCompaniesCount = followingCount,
                Posts = userPosts.Select(p => new ProfilePostViewModel
                {
                    Id = p.Id,
                    AuthorName = fullName,
                    AuthorHeadline = targetUser.Headline,
                    AuthorAvatarUrl = targetUser.AvatarUrl,
                    Content = p.Content,
                    ImageUrl = p.ImageUrl,
                    TimeAgo = FormatTimeAgo(p.CreatedAt),
                    LikesCount = p.Likes.Count,
                    CommentsCount = p.Comments.Count
                }).ToList()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateProfile(EditProfileViewModel model)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (!string.IsNullOrWhiteSpace(model.FirstName))
            {
                currentUser.FirstName = model.FirstName.Trim();
            }

            if (!string.IsNullOrWhiteSpace(model.LastName))
            {
                currentUser.LastName = model.LastName.Trim();
            }

            currentUser.Headline = string.IsNullOrWhiteSpace(model.Headline) ? "--" : model.Headline.Trim();
            currentUser.Location = string.IsNullOrWhiteSpace(model.Location) ? currentUser.Location : model.Location.Trim();
            currentUser.Industry = string.IsNullOrWhiteSpace(model.Industry) ? "Software Development" : model.Industry.Trim();
            currentUser.About = (model.About ?? string.Empty).Trim();
            currentUser.IsOpenToWork = model.IsOpenToWork;

            if (model.AvatarFile != null && model.AvatarFile.Length > 0)
            {
                currentUser.AvatarUrl = await SaveUploadedImageAsync(model.AvatarFile, "avatars", $"{currentUser.Id}_{Guid.NewGuid():N}");
            }

            if (model.BannerFile != null && model.BannerFile.Length > 0)
            {
                currentUser.BannerUrl = await SaveUploadedImageAsync(model.BannerFile, "banners", $"{currentUser.Id}_{Guid.NewGuid():N}");
            }

            await _userManager.UpdateAsync(currentUser);
            return RedirectToAction(nameof(Index), new { slug = currentUser.ProfileSlug });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateAbout(string about)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return RedirectToAction("Login", "Account");
            }

            currentUser.About = (about ?? string.Empty).Trim();
            await _userManager.UpdateAsync(currentUser);
            return RedirectToAction(nameof(Index), new { slug = currentUser.ProfileSlug });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleOpenToWork()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return Unauthorized();
            }

            currentUser.IsOpenToWork = !currentUser.IsOpenToWork;
            await _userManager.UpdateAsync(currentUser);

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(new { isOpenToWork = currentUser.IsOpenToWork });
            }

            return RedirectToAction(nameof(Index), new { slug = currentUser.ProfileSlug });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateProfilePost(string content)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var trimmed = (content ?? string.Empty).Trim();
            if (!string.IsNullOrEmpty(trimmed))
            {
                _context.Posts.Add(new Post
                {
                    AuthorId = currentUser.Id,
                    Content = trimmed,
                    CreatedAt = DateTime.UtcNow
                });
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index), new { slug = currentUser.ProfileSlug });
        }

        private async Task<string> SaveUploadedImageAsync(IFormFile file, string folder, string baseName)
        {
            var uploadsDir = Path.Combine(_environment.WebRootPath, "uploads", folder);
            Directory.CreateDirectory(uploadsDir);

            var extension = Path.GetExtension(file.FileName);
            var fileName = $"{baseName}{extension}";
            var filePath = Path.Combine(uploadsDir, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return $"/uploads/{folder}/{fileName}";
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