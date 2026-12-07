using Microsoft.AspNetCore.Http;

namespace CloneLinkedIn.ViewModels
{
    public class ProfilePostViewModel
    {
        public int Id { get; set; }
        public string AuthorName { get; set; } = string.Empty;
        public string AuthorHeadline { get; set; } = string.Empty;
        public string AuthorAvatarUrl { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public string TimeAgo { get; set; } = string.Empty;
        public int LikesCount { get; set; }
        public int CommentsCount { get; set; }
    }

    public class ProfileIndexViewModel
    {
        public string UserId { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Headline { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string Industry { get; set; } = string.Empty;
        public string About { get; set; } = string.Empty;
        public bool IsStudent { get; set; }
        public string? UniversityOrCompany { get; set; }
        public string? Specialty { get; set; }
        public int? StartYear { get; set; }
        public string AvatarUrl { get; set; } = string.Empty;
        public string? BannerUrl { get; set; }
        public string ProfileSlug { get; set; } = string.Empty;
        public bool IsOpenToWork { get; set; }
        public bool IsOwnProfile { get; set; }
        public string ConnectionStatus { get; set; } = "None";
        public int ConnectionsCount { get; set; }
        public int FollowingCompaniesCount { get; set; }
        public List<ProfilePostViewModel> Posts { get; set; } = new List<ProfilePostViewModel>();
    }

    public class EditProfileViewModel
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Headline { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string Industry { get; set; } = string.Empty;
        public string About { get; set; } = string.Empty;
        public bool IsOpenToWork { get; set; }
        public IFormFile? AvatarFile { get; set; }
        public IFormFile? BannerFile { get; set; }
    }
}