namespace CloneLinkedIn.Models
{
    public class Notification
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }

        public string ActorName { get; set; } = string.Empty;
        public string ActorAvatarUrl { get; set; } = string.Empty;
        public string Category { get; set; } = "All"; // "All" | "Jobs" | "Posts" | "Mentions"
        public string Text { get; set; } = string.Empty;
        public string LinkUrl { get; set; } = "#";
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}