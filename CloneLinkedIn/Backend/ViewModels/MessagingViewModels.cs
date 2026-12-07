namespace CloneLinkedIn.ViewModels
{
    public class ChatThreadSummaryViewModel
    {
        public string UserId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Headline { get; set; } = string.Empty;
        public string AvatarUrl { get; set; } = string.Empty;
        public string ProfileSlug { get; set; } = string.Empty;
        public string LastMessageText { get; set; } = string.Empty;
        public string LastMessageTime { get; set; } = string.Empty;
        public DateTime LastActivityAt { get; set; }
        public int UnreadCount { get; set; }
        public bool IsOnline { get; set; }
    }

    public class ChatMessageItemViewModel
    {
        public int Id { get; set; }
        public string SenderId { get; set; } = string.Empty;
        public string SenderName { get; set; } = string.Empty;
        public string SenderAvatarUrl { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;
        public string SentTime { get; set; } = string.Empty;
        public string DateLabel { get; set; } = string.Empty;
        public bool IsMine { get; set; }
        public bool IsSystem { get; set; }
    }

    public class MessagingIndexViewModel
    {
        public string CurrentUserId { get; set; } = string.Empty;
        public string CurrentUserName { get; set; } = string.Empty;
        public string CurrentUserAvatarUrl { get; set; } = string.Empty;
        public string SearchQuery { get; set; } = string.Empty;
        public string Filter { get; set; } = "all";
        public string SelectedUserId { get; set; } = string.Empty;
        public string SelectedUserFullName { get; set; } = string.Empty;
        public string SelectedUserHeadline { get; set; } = string.Empty;
        public string SelectedUserAvatarUrl { get; set; } = string.Empty;
        public string SelectedUserProfileSlug { get; set; } = string.Empty;
        public List<ChatThreadSummaryViewModel> Threads { get; set; } = new List<ChatThreadSummaryViewModel>();
        public List<ChatMessageItemViewModel> Messages { get; set; } = new List<ChatMessageItemViewModel>();
    }
}