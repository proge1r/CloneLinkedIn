namespace CloneLinkedIn.Models
{
    public class Post
    {
        public int Id { get; set; }
        public string AuthorId { get; set; } = string.Empty;
        public ApplicationUser? Author { get; set; }

        public string Content { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<PostLike> Likes { get; set; } = new List<PostLike>();
        public ICollection<PostComment> Comments { get; set; } = new List<PostComment>();
    }
}