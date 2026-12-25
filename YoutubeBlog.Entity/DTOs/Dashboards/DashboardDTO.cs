using System;
using System.Collections.Generic;
using System.Text;

namespace YoutubeBlog.Entity.DTOs.Dashboards
{
    public class DashboardDTO
    {
        public int ArticleCount { get; set; }
        public int TotalViewCount { get; set; }
        public string? MostReadTitle { get; set; }
        public int CategoryCount { get; set; }
        public int DeletedArticleCount { get; set; }
        public int UserCount { get; set; }
        public int TotalCommentCount { get; set; }
        public int PendingCommentCount { get; set; }
    }
}
