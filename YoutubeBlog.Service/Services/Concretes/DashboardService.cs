using System.ComponentModel.Design;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using YoutubeBlog.Data.UnitOfWorks;
using YoutubeBlog.Entity.DTOs.Dashboards;
using YoutubeBlog.Entity.Entities;
using YoutubeBlog.Service.Extensions;
using YoutubeBlog.Service.Services.Abstractions;

namespace YoutubeBlog.Service.Services.Concretes
{
    public class DashboardService : IDashboardService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly UserManager<AppUser> userManager;
        private readonly IHttpContextAccessor httpContextAccessor;
        private ClaimsPrincipal User => httpContextAccessor.HttpContext.User;
        private bool IsEditor => User.IsInRole("Admin") || User.IsInRole("Moderator");

        public DashboardService(IUnitOfWork unitOfWork, UserManager<AppUser> userManager, IHttpContextAccessor httpContextAccessor)
                {
            this.unitOfWork = unitOfWork;
            this.userManager = userManager;
            this.httpContextAccessor = httpContextAccessor;
        }

        public async Task<DashboardDTO> GetSummaryAsync()
        {
            var userId = User.GetLoggedInUserId();
            var isEditor = IsEditor;

            var articles = await unitOfWork.GetRepository<Article>().GetAllAsync(x => isEditor || x.UserId == userId);

            var active = articles.Where(x => !x.IsDeleted).ToList();

            return new DashboardDTO
            {
                ArticleCount = active.Count,
                TotalViewCount = active.Sum(x => x.ViewCount),
                MostReadTitle = active.OrderByDescending(x => x.ViewCount).FirstOrDefault()?.Title,
                DeletedArticleCount = articles.Count - active.Count,
                CategoryCount = isEditor ? await GetTotalCategoryCount() : 0,
                UserCount = User.IsInRole("Admin") ? await GetTotalUserCount() : 0,
                PendingCommentCount = isEditor ? await unitOfWork.GetRepository<Comment>().CountAsync(x => !x.IsApproved) : 0,
                TotalCommentCount = isEditor ? await unitOfWork.GetRepository<Comment>().CountAsync() : 0,
            };


        }

        public async Task<List<int>> GetYearlyArticleCounts() 
        {
            var userId = User.GetLoggedInUserId();
            var isEditor = IsEditor;
            var articles = await unitOfWork.GetRepository<Article>()
                .GetAllAsync(x => !x.IsDeleted && (isEditor || x.UserId == userId));

            var startDate = DateTime.Now.Date;
            startDate = new DateTime(startDate.Year, 1, 1);

            List<int> datas = new();

            for (int i = 1; i <= 12; i++) {
                var startedDate = new DateTime(startDate.Year, i, 1);
                var endedDate = startedDate.AddMonths(1);
                var data = articles.Where(x => x.CreatedDate >= startedDate && x.CreatedDate < endedDate).Count();
                datas.Add(data);
            }

            return datas;

        }

        public async Task<int> GetTotalArticleCount()
    => await unitOfWork.GetRepository<Article>().CountAsync(x => !x.IsDeleted);

        public async Task<int> GetTotalCategoryCount()
    => await unitOfWork.GetRepository<Category>().CountAsync(x => !x.IsDeleted);

        public async Task<int> GetTotalUserCount()
        {
            return await userManager.Users.CountAsync();
        }
    }
}
