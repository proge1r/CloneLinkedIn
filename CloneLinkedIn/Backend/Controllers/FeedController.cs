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
    public class FeedController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public FeedController(
            UserManager<ApplicationUser> userManager,
            ApplicationDbContext context,
            IWebHostEnvironment environment)
        {
            _userManager = userManager;
            _context = context;
            _environment = environment;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string sort = "top")
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var normalizedSort = sort?.ToLower() == "recent" ? "recent" : "top";

            var postsQuery = _context.Posts
                .Include(p => p.Author)
                .Include(p => p.Likes)
                .Include(p => p.Comments)
                    .ThenInclude(c => c.Author)
                .AsQueryable();

            var postsList = normalizedSort == "recent"
                ? await postsQuery.OrderByDescending(p => p.CreatedAt).ToListAsync()
                : await postsQuery
                    .OrderByDescending(p => p.Likes.Count + p.Comments.Count)
                    .ThenByDescending(p => p.CreatedAt)
                    .ToListAsync();

            var followedCompanyIds = await _context.CompanyFollows
                .Where(cf => cf.UserId == currentUser.Id)
                .Select(cf => cf.CompanyId)
                .ToListAsync();

            var companies = await _context.Companies
                .OrderByDescending(c => c.FollowersCount)
                .Take(3)
                .ToListAsync();

            var postViewModels = postsList.Select(p => new FeedPostItemViewModel
            {
                Id = p.Id,
                AuthorId = p.AuthorId,
                AuthorName = p.Author != null ? $"{p.Author.FirstName} {p.Author.LastName}" : "LinkedIn Member",
                AuthorHeadline = p.Author?.Headline ?? "--",
                AuthorAvatarUrl = p.Author?.AvatarUrl ?? "https://ui-avatars.com/api/?name=Member&background=0A66C2&color=fff",
                AuthorSlug = p.Author?.ProfileSlug ?? string.Empty,
                TimeAgo = FormatTimeAgo(p.CreatedAt),
                Content = p.Content,
                ImageUrl = p.ImageUrl,
                LikesCount = p.Likes.Count,
                IsLikedByCurrentUser = p.Likes.Any(l => l.UserId == currentUser.Id),
                CommentsCount = p.Comments.Count,
                IsOwnPost = p.AuthorId == currentUser.Id,
                Comments = p.Comments
                    .OrderBy(c => c.CreatedAt)
                    .Select(c => new FeedCommentItemViewModel
                    {
                        Id = c.Id,
                        AuthorName = c.Author != null ? $"{c.Author.FirstName} {c.Author.LastName}" : "LinkedIn Member",
                        AuthorHeadline = c.Author?.Headline ?? "--",
                        AuthorAvatarUrl = c.Author?.AvatarUrl ?? "https://ui-avatars.com/api/?name=Member&background=0A66C2&color=fff",
                        Content = c.Content,
                        TimeAgo = FormatTimeAgo(c.CreatedAt)
                    })
                    .ToList()
            }).ToList();

            var model = new FeedIndexViewModel
            {
                CurrentUserAvatarUrl = currentUser.AvatarUrl,
                CurrentUserFullName = $"{currentUser.FirstName} {currentUser.LastName}",
                SortBy = normalizedSort,
                ProfileViewersCount = 48,
                PostImpressionsCount = postsList.Where(p => p.AuthorId == currentUser.Id).Sum(p => p.Likes.Count * 14 + 35) + 64,
                Posts = postViewModels,
                RecommendedCompanies = companies.Select(c => new FeedRecommendationViewModel
                {
                    Id = c.Id,
                    Name = c.Name,
                    Subtitle = $"Company \u2022 {c.Industry}",
                    AvatarUrl = c.LogoUrl,
                    IsFollowing = followedCompanyIds.Contains(c.Id)
                }).ToList()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreatePost(string content, string? imageUrl, IFormFile? imageFile)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var trimmedContent = (content ?? string.Empty).Trim();
            string? finalImageUrl = string.IsNullOrWhiteSpace(imageUrl) ? null : imageUrl.Trim();

            if (imageFile != null && imageFile.Length > 0)
            {
                var uploadsDir = Path.Combine(_environment.WebRootPath, "uploads", "posts");
                Directory.CreateDirectory(uploadsDir);

                var extension = Path.GetExtension(imageFile.FileName);
                var fileName = $"{Guid.NewGuid():N}{extension}";
                var filePath = Path.Combine(uploadsDir, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await imageFile.CopyToAsync(stream);
                }

                finalImageUrl = $"/uploads/posts/{fileName}";
            }

            if (!string.IsNullOrEmpty(trimmedContent) || !string.IsNullOrEmpty(finalImageUrl))
            {
                var post = new Post
                {
                    AuthorId = currentUser.Id,
                    Content = trimmedContent,
                    ImageUrl = finalImageUrl,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Posts.Add(post);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleLike(int postId)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return Unauthorized();
            }

            var post = await _context.Posts
                .Include(p => p.Likes)
                .FirstOrDefaultAsync(p => p.Id == postId);

            if (post == null)
            {
                return NotFound();
            }

            var existingLike = post.Likes.FirstOrDefault(l => l.UserId == currentUser.Id);
            bool liked;

            if (existingLike != null)
            {
                _context.PostLikes.Remove(existingLike);
                liked = false;
            }
            else
            {
                _context.PostLikes.Add(new PostLike
                {
                    PostId = post.Id,
                    UserId = currentUser.Id
                });
                liked = true;
            }

            await _context.SaveChangesAsync();
            var likesCount = await _context.PostLikes.CountAsync(l => l.PostId == post.Id);

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(new { liked, likesCount });
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddComment(int postId, string content)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return Unauthorized();
            }

            var trimmed = (content ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(trimmed))
            {
                return RedirectToAction(nameof(Index));
            }

            var comment = new PostComment
            {
                PostId = postId,
                AuthorId = currentUser.Id,
                Content = trimmed,
                CreatedAt = DateTime.UtcNow
            };

            _context.PostComments.Add(comment);
            await _context.SaveChangesAsync();

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(new
                {
                    id = comment.Id,
                    authorName = $"{currentUser.FirstName} {currentUser.LastName}",
                    authorHeadline = currentUser.Headline,
                    authorAvatarUrl = currentUser.AvatarUrl,
                    content = comment.Content,
                    timeAgo = "Just now"
                });
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeletePost(int postId)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return Unauthorized();
            }

            var post = await _context.Posts.FirstOrDefaultAsync(p => p.Id == postId && p.AuthorId == currentUser.Id);
            if (post != null)
            {
                _context.Posts.Remove(post);
                await _context.SaveChangesAsync();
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

            var existingFollow = await _context.CompanyFollows
                .FirstOrDefaultAsync(cf => cf.UserId == currentUser.Id && cf.CompanyId == companyId);

            bool following;
            if (existingFollow != null)
            {
                _context.CompanyFollows.Remove(existingFollow);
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

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(new { following });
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