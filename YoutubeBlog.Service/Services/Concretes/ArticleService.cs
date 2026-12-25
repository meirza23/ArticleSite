using System.Security.Claims;
using AutoMapper;
using Ganss.Xss;
using Microsoft.AspNetCore.Http;
using YoutubeBlog.Data.UnitOfWorks;
using YoutubeBlog.Entity.DTOs.Articles;
using YoutubeBlog.Entity.Entities;
using YoutubeBlog.Entity.Enums;
using YoutubeBlog.Service.Extensions;
using YoutubeBlog.Service.Helpers.Images;
using YoutubeBlog.Service.Services.Abstractions;

namespace YoutubeBlog.Service.Services.Concretes
{
    public class ArticleService : IArticleService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;
        private readonly IHttpContextAccessor httpContextAccessor;
        private readonly IImageHelper imageHelper;

        private ClaimsPrincipal User => httpContextAccessor.HttpContext.User;

        public ArticleService(IUnitOfWork unitOfWork, IMapper mapper, IHttpContextAccessor httpContextAccessor, IImageHelper imageHelper)
        {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
            this.httpContextAccessor = httpContextAccessor;
            this.imageHelper = imageHelper;

        }

        private static string CleanHtml(string content) => new HtmlSanitizer().Sanitize(content ?? "");
        private bool IsEditor => User.IsInRole("Admin") || User.IsInRole("Moderator");

        private void EnsureCanEdit(Article article)
        {
            if (article is null)
                throw new UnauthorizedAccessException();

            if (!IsEditor && article.UserId != User.GetLoggedInUserId())
                throw new UnauthorizedAccessException();
        }

        public async Task<ArticleListDTO> GetAllByPagingAsync(Guid? categoryId,int currentPage = 1,int pageSize = 3, bool isAscending = false)
        {
            pageSize = pageSize < 1 || pageSize > 20 ? 3 : pageSize;

            var articles = categoryId == null 
                ? await unitOfWork.GetRepository<Article>().GetAllAsync(a => !a.IsDeleted && a.IsApproved, a=> a.Category, i => i.Image, u=>u.User)
                : await unitOfWork.GetRepository<Article>().GetAllAsync(a => a.CategoryId == categoryId && !a.IsDeleted && a.IsApproved, x=> x.Category, i => i.Image, u => u.User);

            var sortedArticles = isAscending
                ? articles.OrderBy(x => x.CreatedDate).Skip((currentPage - 1) * pageSize).Take(pageSize).ToList()
                : articles.OrderByDescending(x => x.CreatedDate).Skip((currentPage - 1) * pageSize).Take(pageSize).ToList();

            return new ArticleListDTO
            {
                Articles = sortedArticles,
                CategoryId = categoryId == null ? null : categoryId.Value,
                CurrentPage = currentPage,
                PageSize = pageSize,
                TotalCount = articles.Count,
                IsAscending = isAscending
            };
        }

        public async Task CreateArticleAsync(ArticleAddDTO articleAddDTO)
        {
            var userId = User.GetLoggedInUserId();
            var userEmail = User.GetLoggedInUserEmail();

            Guid? imageId = null;

            if (articleAddDTO.Photo != null)
            {
                var imageUpload = await imageHelper.Upload(articleAddDTO.Title, articleAddDTO.Photo, ImageType.Post);
                Image image = new(imageUpload.FullName, articleAddDTO.Photo.ContentType, userEmail);
                await unitOfWork.GetRepository<Image>().AddAsync(image);
                imageId = image.Id;
            }
            var article = new Article(articleAddDTO.Title, CleanHtml(articleAddDTO.Content) , userId, userEmail, articleAddDTO.CategoryId, imageId);

            article.IsApproved = User.IsInRole("Admin") || User.IsInRole("Moderator");

            await unitOfWork.GetRepository<Article>().AddAsync(article);
            await unitOfWork.SaveAsync();


        }

        public async Task<List<ArticleDTO>> GetAllArticlesWithCategoryNotDeletedAsync()
        {
            var userId = User.GetLoggedInUserId();
            var isEditor = IsEditor;
            var articles = await unitOfWork.GetRepository<Article>().GetAllAsync(x => !x.IsDeleted && (isEditor || x.UserId == userId), x => x.Category, i => i.Image);
            
            var map = mapper.Map<List<ArticleDTO>>(articles);


            return map;
        }
        public async Task<ArticleDTO> GetArticleWithCategoryNotDeletedAsync(Guid articleId)
        {
            var article = await unitOfWork.GetRepository<Article>().GetAsync(x => !x.IsDeleted && x.Id == articleId, x => x.Category, i => i.Image, u => u.User);
            EnsureCanEdit(article);
            var map = mapper.Map<ArticleDTO>(article);


            return map;
        }
        public async Task<string> UpdateArticleAsync(ArticleUpdateDTO articleUpdateDTO)
        {
            var userEmail = User.GetLoggedInUserEmail();

            var article = await unitOfWork.GetRepository<Article>()
                .GetAsync(x => !x.IsDeleted && x.Id == articleUpdateDTO.Id, x => x.Category, i => i.Image);
            EnsureCanEdit(article);
            var oldTitle = article.Title;

            if (articleUpdateDTO.Photo != null)
            {
            
                var imageUpload = await imageHelper.Upload(articleUpdateDTO.Title, articleUpdateDTO.Photo, ImageType.Post);
                Image image = new(imageUpload.FullName, articleUpdateDTO.Photo.ContentType, userEmail);
                await unitOfWork.GetRepository<Image>().AddAsync(image);
                article.ImageId = image.Id;

            }


            article.Title = articleUpdateDTO.Title;
            article.Content = CleanHtml(articleUpdateDTO.Content);
            article.CategoryId = articleUpdateDTO.CategoryId;
            article.ModifiedDate = DateTime.Now;
            article.ModifiedBy = userEmail;
            if (!IsEditor)
                article.IsApproved = false;

            await unitOfWork.GetRepository<Article>().UpdateAsync(article);
            await unitOfWork.SaveAsync();

            return oldTitle;
        }

        public async Task<string> SafeDeleteArticleAsync(Guid articleId)
        {
            var userEmail = User.GetLoggedInUserEmail();
            var article = await unitOfWork.GetRepository<Article>().GetByGuidAsync(articleId);
            EnsureCanEdit(article);
            
            article.IsDeleted = true;
            article.DeletedDate = DateTime.Now;
            article.DeletedBy = userEmail;

            await unitOfWork.GetRepository<Article>().UpdateAsync(article);
            await unitOfWork.SaveAsync();

            return article.Title;
        }

        public async Task<string> UndoDeleteArticleAsync(Guid articleId)
        {
  
            var article = await unitOfWork.GetRepository<Article>().GetByGuidAsync(articleId);
            EnsureCanEdit(article);

            article.IsDeleted = false;
            article.DeletedDate = null;
            article.DeletedBy = null;

            await unitOfWork.GetRepository<Article>().UpdateAsync(article);
            await unitOfWork.SaveAsync();

            return article.Title;
        }

        public async Task<List<ArticleDTO>> GetAllArticlesWithCategoryDeletedAsync()
        {
            var userId = User.GetLoggedInUserId();
            var isEditor = IsEditor;
            var articles = await unitOfWork.GetRepository<Article>().GetAllAsync(x => x.IsDeleted && (isEditor || x.UserId == userId), x => x.Category);
            var map = mapper.Map<List<ArticleDTO>>(articles);

            return map;
        }

        public async Task<ArticleListDTO> SearchAsync(string keyword, int currentPage = 1, int pageSize = 3, bool isAscending = false)
        {
            pageSize = pageSize < 1 || pageSize > 20 ? 3 : pageSize;

            var articles = await unitOfWork.GetRepository<Article>().GetAllAsync(a => !a.IsDeleted && a.IsApproved && (a.Title.Contains(keyword) || a.Content.Contains(keyword) || a.Category.Name.Contains(keyword)),a => a.Category, i => i.Image, u => u.User);
                 
            var sortedArticles = isAscending
                ? articles.OrderBy(x => x.CreatedDate).Skip((currentPage - 1) * pageSize).Take(pageSize).ToList()
                : articles.OrderByDescending(x => x.CreatedDate).Skip((currentPage - 1) * pageSize).Take(pageSize).ToList();

            return new ArticleListDTO
            {
                Articles = sortedArticles,
                CurrentPage = currentPage,
                PageSize = pageSize,
                TotalCount = articles.Count,
                IsAscending = isAscending
            };
        }

        public async Task<ArticleDTO> GetArticleDetailForVisitorAsync(Guid articleId)
        {
            var article = await unitOfWork.GetRepository<Article>()
                .GetAsync(x => !x.IsDeleted && x.Id == articleId && x.IsApproved, x => x.Category, i => i.Image, u => u.User);
           
            return mapper.Map<ArticleDTO>(article);
        }

        public async Task<List<ArticleDTO>> GetMostReadArticlesAsync(int count = 3)
        {
            var articles = await unitOfWork.GetRepository<Article>().GetAllAsync(x => !x.IsDeleted && x.IsApproved);

            var mostRead = articles
                .OrderByDescending(x => x.ViewCount)
                .ThenByDescending(x => x.CreatedDate)
                .Take(count)
                .ToList();

            return mapper.Map<List<ArticleDTO>>(mostRead);
        }
        public async Task<(bool success, string message)> HardDeleteArticleAsync(Guid articleId)
        {
            var article = await unitOfWork.GetRepository<Article>().GetByGuidAsync(articleId);

            if (article is null || !article.IsDeleted)
                return (false, "Makale çöp kutusunda bulunamadı.");

            await unitOfWork.GetRepository<Article>().DeleteAsync(article);
            await unitOfWork.SaveAsync();

            return (true, $"{article.Title} adlı makale kalıcı olarak silindi.");
        }

        public async Task<(bool success,string message)> ApproveArticleAsync(Guid articleId)
        {
            var article = await unitOfWork.GetRepository<Article>().GetByGuidAsync(articleId);

            if (article == null)
                return (false, "Makale bulunamadı.");

            article.IsApproved = true;

            await unitOfWork.GetRepository<Article>().UpdateAsync(article);
            await unitOfWork.SaveAsync();

            return (true, $"{article.Title} başlıklı makale onaylandı ve yayınlandı.");
        }
    }
}
