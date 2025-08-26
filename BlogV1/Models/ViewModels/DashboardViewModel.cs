namespace BlogV1.Models.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalBlogCount { get; set; }
        public int TotalViewCount { get; set; }
        public String MostViewedBlog { get; set; }
        public Blog LatesBlog { get; set; }
        public int TotalCommentCount { get; set; }

        public Blog MostCommentedBlog { get; set; }
        public int TodayCommentCount  { get; set; }
    }
}
