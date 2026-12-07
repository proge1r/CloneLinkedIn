namespace CloneLinkedIn.ViewModels
{
    public class FeedCommentItemViewModel
    {
        public int Id { get; set; }
        public string AuthorName { get; set; } = string.Empty;
        public string AuthorHeadline { get; set; } = string.Empty;
        public string AuthorAvatarUrl { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string TimeAgo { get; set; } = string.Empty;
    }

    public class FeedPostItemViewModel
    {
        public int Id { get; set; }
        public string AuthorId { get; set; } = string.Empty;
        public string AuthorName { get; set; } = string.Empty;
        public string AuthorHeadline { get; set; } = string.Empty;
        public string AuthorAvatarUrl { get; set; } = string.Empty;
        public string AuthorSlug { get; set; } = string.Empty;
        public string TimeAgo { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public int LikesCount { get; set; }
        public bool IsLikedByCurrentUser { get; set; }
        public int CommentsCount { get; set; }
        public bool IsOwnPost { get; set; }
        public List<FeedCommentItemViewModel> Comments { get; set; } = new List<FeedCommentItemViewModel>();
    }

    public class FeedRecommendationViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Subtitle { get; set; } = string.Empty;
        public string AvatarUrl { get; set; } = string.Empty;
        public bool IsFollowing { get; set; }
    }

    public class FeedIndexViewModel
    {
        public string CurrentUserAvatarUrl { get; set; } = string.Empty;
        public string CurrentUserFullName { get; set; } = string.Empty;
        public string SortBy { get; set; } = "top";
        public int ProfileViewersCount { get; set; } = 42;
        public int PostImpressionsCount { get; set; } = 128;
        public List<FeedPostItemViewModel> Posts { get; set; } = new List<FeedPostItemViewModel>();
        public List<FeedRecommendationViewModel> RecommendedCompanies { get; set; } = new List<FeedRecommendationViewModel>();
    }
}