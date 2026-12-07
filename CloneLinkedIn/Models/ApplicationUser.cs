using Microsoft.AspNetCore.Identity;

namespace CloneLinkedIn.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Headline { get; set; } = "--";
        public string Location { get; set; } = string.Empty;
        public string? Industry { get; set; }
        public string? About { get; set; }

        public bool IsStudent { get; set; }
        public string? UniversityOrCompany { get; set; }
        public string? Specialty { get; set; }
        public int? StartYear { get; set; }

        public string AvatarUrl { get; set; } = "/images/default-avatar.svg";
        public string BannerUrl { get; set; } = "/images/default-banner.svg";
        public string ProfileSlug { get; set; } = string.Empty;
        public bool IsOpenToWork { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Post> Posts { get; set; } = new List<Post>();
        public ICollection<CompanyFollow> CompanyFollows { get; set; } = new List<CompanyFollow>();
        public ICollection<SavedJob> SavedJobs { get; set; } = new List<SavedJob>();
    }
}