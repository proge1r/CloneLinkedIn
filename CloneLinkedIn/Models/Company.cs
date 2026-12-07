namespace CloneLinkedIn.Models
{
    public class Company
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Industry { get; set; } = string.Empty;
        public string Tagline { get; set; } = string.Empty;
        public string LogoUrl { get; set; } = string.Empty;
        public int FollowersCount { get; set; }

        public ICollection<CompanyFollow> Followers { get; set; } = new List<CompanyFollow>();
    }
}