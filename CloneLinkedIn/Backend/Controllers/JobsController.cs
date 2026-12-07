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
    public class JobsController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;

        public JobsController(
            UserManager<ApplicationUser> userManager,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? q, string? location, string? workType, string tab = "all", int? jobId = null)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var normalizedTab = tab?.ToLower() == "saved" ? "saved" : "all";
            var normalizedWorkType = string.IsNullOrWhiteSpace(workType) ? "All" : workType.Trim();

            var savedJobIds = await _context.SavedJobs
                .Where(sj => sj.UserId == currentUser.Id)
                .Select(sj => sj.JobPostingId)
                .ToListAsync();

            var appliedTitles = await _context.Notifications
                .Where(n => n.UserId == currentUser.Id && n.Category == "Jobs" && n.Text.StartsWith("You applied for "))
                .Select(n => n.Text)
                .ToListAsync();

            var jobsQuery = _context.JobPostings.AsQueryable();

            if (normalizedTab == "saved")
            {
                jobsQuery = jobsQuery.Where(j => savedJobIds.Contains(j.Id));
            }

            if (!string.IsNullOrWhiteSpace(q))
            {
                var term = q.Trim().ToLower();
                jobsQuery = jobsQuery.Where(j =>
                    j.Title.ToLower().Contains(term) ||
                    j.CompanyName.ToLower().Contains(term) ||
                    j.Description.ToLower().Contains(term));
            }

            if (!string.IsNullOrWhiteSpace(location))
            {
                var locTerm = location.Trim().ToLower();
                jobsQuery = jobsQuery.Where(j => j.Location.ToLower().Contains(locTerm));
            }

            if (!string.Equals(normalizedWorkType, "All", StringComparison.OrdinalIgnoreCase))
            {
                jobsQuery = jobsQuery.Where(j => j.WorkType.ToLower() == normalizedWorkType.ToLower());
            }

            var jobsList = await jobsQuery
                .OrderByDescending(j => j.PostedAt)
                .ToListAsync();

            var jobItems = jobsList.Select((j, idx) => new JobItemViewModel
            {
                Id = j.Id,
                Title = j.Title,
                CompanyName = j.CompanyName,
                CompanyLogoUrl = j.CompanyLogoUrl,
                Location = j.Location,
                WorkType = j.WorkType,
                Description = j.Description,
                TimeAgo = FormatTimeAgo(j.PostedAt),
                ApplicantsCount = (idx + 1) * 17 + 9,
                IsSaved = savedJobIds.Contains(j.Id),
                IsApplied = appliedTitles.Any(t => t.Contains(j.Title) && t.Contains(j.CompanyName))
            }).ToList();

            var selectedId = jobId.HasValue && jobItems.Any(j => j.Id == jobId.Value)
                ? jobId.Value
                : (jobItems.FirstOrDefault()?.Id ?? 0);

            var model = new JobsIndexViewModel
            {
                ActiveTab = normalizedTab,
                Query = q ?? string.Empty,
                LocationFilter = location ?? string.Empty,
                WorkTypeFilter = normalizedWorkType,
                SelectedJobId = selectedId,
                SavedJobsCount = savedJobIds.Count,
                UserFullName = $"{currentUser.FirstName} {currentUser.LastName}",
                UserEmail = currentUser.Email ?? string.Empty,
                UserHeadline = currentUser.Headline,
                UserAvatarUrl = currentUser.AvatarUrl,
                Jobs = jobItems
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleSave(int jobId)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return Unauthorized();
            }

            var job = await _context.JobPostings.FirstOrDefaultAsync(j => j.Id == jobId);
            if (job == null)
            {
                return NotFound();
            }

            var existing = await _context.SavedJobs
                .FirstOrDefaultAsync(sj => sj.UserId == currentUser.Id && sj.JobPostingId == jobId);

            bool saved;
            if (existing != null)
            {
                _context.SavedJobs.Remove(existing);
                saved = false;
            }
            else
            {
                _context.SavedJobs.Add(new SavedJob
                {
                    UserId = currentUser.Id,
                    JobPostingId = jobId,
                    SavedAt = DateTime.UtcNow
                });
                saved = true;
            }

            await _context.SaveChangesAsync();
            var savedCount = await _context.SavedJobs.CountAsync(sj => sj.UserId == currentUser.Id);

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(new { saved, savedCount });
            }

            return RedirectToAction(nameof(Index), new { jobId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Apply(int jobId)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return Unauthorized();
            }

            var job = await _context.JobPostings.FirstOrDefaultAsync(j => j.Id == jobId);
            if (job == null)
            {
                return NotFound();
            }

            _context.Notifications.Add(new Notification
            {
                UserId = currentUser.Id,
                ActorName = job.CompanyName,
                ActorAvatarUrl = job.CompanyLogoUrl,
                Category = "Jobs",
                Text = $"You applied for {job.Title} at {job.CompanyName}. Your profile was shared with the hiring team.",
                LinkUrl = $"/Jobs?jobId={job.Id}",
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(new { applied = true });
            }

            return RedirectToAction(nameof(Index), new { jobId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateJob(string title, string companyName, string location, string workType, string description)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (!string.IsNullOrWhiteSpace(title) && !string.IsNullOrWhiteSpace(companyName))
            {
                var cleanCompany = companyName.Trim();
                var job = new JobPosting
                {
                    Title = title.Trim(),
                    CompanyName = cleanCompany,
                    CompanyLogoUrl = $"https://ui-avatars.com/api/?name={Uri.EscapeDataString(cleanCompany)}&background=0A66C2&color=fff&size=128",
                    Location = string.IsNullOrWhiteSpace(location) ? "Odesa, Ukraine" : location.Trim(),
                    WorkType = string.IsNullOrWhiteSpace(workType) ? "Remote" : workType.Trim(),
                    Description = string.IsNullOrWhiteSpace(description)
                        ? "We are looking for a motivated engineer to join our product development team."
                        : description.Trim(),
                    PostedAt = DateTime.UtcNow
                };

                _context.JobPostings.Add(job);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index), new { jobId = job.Id });
            }

            return RedirectToAction(nameof(Index));
        }

        private static string FormatTimeAgo(DateTime postedAt)
        {
            var span = DateTime.UtcNow - postedAt;
            if (span.TotalMinutes < 60) return "Just now";
            if (span.TotalHours < 24) return $"{(int)span.TotalHours} hours ago";
            if (span.TotalDays < 7) return $"{(int)span.TotalDays} days ago";
            return $"{(int)(span.TotalDays / 7)} weeks ago";
        }
    }
}