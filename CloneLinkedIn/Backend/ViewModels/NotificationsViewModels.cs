namespace CloneLinkedIn.ViewModels
{
    public class NotificationItemViewModel
    {
        public int Id { get; set; }
        public string ActorName { get; set; } = string.Empty;
        public string ActorAvatarUrl { get; set; } = string.Empty;
        public string Category { get; set; } = "All";
        public string Text { get; set; } = string.Empty;
        public string LinkUrl { get; set; } = "/Feed";
        public bool IsRead { get; set; }
        public string TimeAgo { get; set; } = string.Empty;
    }

    public class NotificationsIndexViewModel
    {
        public string ActiveCategory { get; set; } = "All";
        public int UnreadCount { get; set; }
        public List<NotificationItemViewModel> Notifications { get; set; } = new List<NotificationItemViewModel>();
    }
}