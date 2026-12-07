namespace CloneLinkedIn.Models
{
    public class CompanyFollow
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }

        public int CompanyId { get; set; }
        public Company? Company { get; set; }
    }
}