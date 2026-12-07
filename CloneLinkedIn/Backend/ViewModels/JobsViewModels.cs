namespace CloneLinkedIn.ViewModels
{
    public class JobItemViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public string CompanyLogoUrl { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string WorkType { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string TimeAgo { get; set; } = string.Empty;
        public int ApplicantsCount { get; set; }
        public bool IsSaved { get; set; }
        public bool IsApplied { get; set; }
    }

    public class JobsIndexViewModel
    {
        public string ActiveTab { get; set; } = "all";
        public string Query { get; set; } = string.Empty;
        public string LocationFilter { get; set; } = string.Empty;
        public string WorkTypeFilter { get; set; } = "All";
        public int SelectedJobId { get; set; }
        public int SavedJobsCount { get; set; }
        public string UserFullName { get; set; } = string.Empty;
        public string UserEmail { get; set; } = string.Empty;
        public string UserHeadline { get; set; } = string.Empty;
        public string UserAvatarUrl { get; set; } = string.Empty;
        public List<JobItemViewModel> Jobs { get; set; } = new List<JobItemViewModel>();
    }
}