namespace CloneLinkedIn.ViewModels
{
    public class NetworkInvitationViewModel
    {
        public int ConnectionId { get; set; }
        public string RequesterId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Headline { get; set; } = string.Empty;
        public string AvatarUrl { get; set; } = string.Empty;
        public string ProfileSlug { get; set; } = string.Empty;
        public int MutualConnectionsCount { get; set; }
        public string TimeAgo { get; set; } = string.Empty;
    }

    public class NetworkPersonSuggestionViewModel
    {
        public string UserId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Headline { get; set; } = string.Empty;
        public string AvatarUrl { get; set; } = string.Empty;
        public string? BannerUrl { get; set; }
        public string ProfileSlug { get; set; } = string.Empty;
        public int MutualConnectionsCount { get; set; }
        public string ConnectionStatus { get; set; } = "None";
    }

    public class NetworkCompanySuggestionViewModel
    {
        public int CompanyId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Industry { get; set; } = string.Empty;
        public string Tagline { get; set; } = string.Empty;
        public string LogoUrl { get; set; } = string.Empty;
        public int FollowersCount { get; set; }
        public bool IsFollowing { get; set; }
    }

    public class NetworkCatchUpEventViewModel
    {
        public string UserId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Headline { get; set; } = string.Empty;
        public string AvatarUrl { get; set; } = string.Empty;
        public string ProfileSlug { get; set; } = string.Empty;
        public string Category { get; set; } = "Job changes";
        public string EventText { get; set; } = string.Empty;
        public string DefaultMessage { get; set; } = string.Empty;
        public string TimeAgo { get; set; } = string.Empty;
    }

    public class NetworkIndexViewModel
    {
        public string ActiveTab { get; set; } = "grow";
        public int ConnectionsCount { get; set; }
        public int FollowingCompaniesCount { get; set; }
        public List<NetworkInvitationViewModel> Invitations { get; set; } = new List<NetworkInvitationViewModel>();
        public List<NetworkPersonSuggestionViewModel> PeopleSuggestions { get; set; } = new List<NetworkPersonSuggestionViewModel>();
        public List<NetworkCompanySuggestionViewModel> CompanySuggestions { get; set; } = new List<NetworkCompanySuggestionViewModel>();
        public List<NetworkCatchUpEventViewModel> CatchUpEvents { get; set; } = new List<NetworkCatchUpEventViewModel>();
    }
}