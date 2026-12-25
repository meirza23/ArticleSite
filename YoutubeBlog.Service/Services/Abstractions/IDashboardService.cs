using System;
using System.Collections.Generic;
using System.Text;
using YoutubeBlog.Entity.DTOs.Dashboards;

namespace YoutubeBlog.Service.Services.Abstractions
{
    public interface IDashboardService
    {
        Task<List<int>> GetYearlyArticleCounts();
        Task<int> GetTotalArticleCount();
        Task<int> GetTotalCategoryCount();
        Task<int> GetTotalUserCount();
        Task<DashboardDTO> GetSummaryAsync();
    }
}
