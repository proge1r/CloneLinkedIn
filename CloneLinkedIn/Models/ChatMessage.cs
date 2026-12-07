namespace CloneLinkedIn.Models
{
    public class ChatMessage
    {
        public int Id { get; set; }

        public string SenderId { get; set; } = string.Empty;
        public ApplicationUser? Sender { get; set; }

        public string ReceiverId { get; set; } = string.Empty;
        public ApplicationUser? Receiver { get; set; }

        public string Text { get; set; } = string.Empty;
        public bool IsRead { get; set; }
        public bool IsSystem { get; set; }
        public DateTime SentAt { get; set; } = DateTime.UtcNow;
    }
}