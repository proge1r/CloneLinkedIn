namespace CloneLinkedIn.Models
{
    public class Connection
    {
        public int Id { get; set; }

        public string RequesterId { get; set; } = string.Empty;
        public ApplicationUser? Requester { get; set; }

        public string AddresseeId { get; set; } = string.Empty;
        public ApplicationUser? Addressee { get; set; }

        public string Status { get; set; } = "Pending"; // "Pending" | "Accepted"
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}