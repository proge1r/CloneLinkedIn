namespace CloneLinkedIn.Models
{
    public class SavedJob
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }

        public int JobPostingId { get; set; }
        public JobPosting? JobPosting { get; set; }

        public DateTime SavedAt { get; set; } = DateTime.UtcNow;
    }
}