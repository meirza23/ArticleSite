using AutoMapper;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NToastNotify;
using YoutubeBlog.Entity.DTOs.Articles;
using YoutubeBlog.Entity.Entities;
using YoutubeBlog.Service.Extensions;
using YoutubeBlog.Service.Services.Abstractions;
using YoutubeBlog.Service.Services.Concretes;
using YoutubeBlog.Web.Consts;

namespace YoutubeBlog.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = RoleConsts.AllRoles)]
    public class ArticleController : Controller
    {
        private readonly IArticleService articleService;
        private readonly ICategoryService categoryService;
        private readonly IMapper mapper;
        private readonly IValidator<Article> validator;
        private readonly IToastNotification toast;

        public ArticleController(IArticleService articleService,ICategoryService categoryService, IMapper mapper, IValidator<Article> validator, IToastNotification toast)
        {
            this.articleService = articleService; 
            this.categoryService = categoryService;
            this.mapper = mapper;
            this.validator = validator;
            this.toast = toast;
        }
        private void Success(string message) => toast.AddSuccessToastMessage(message, new ToastrOptions { Title = "Başarılı" });
        
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var articles = await articleService.GetAllArticlesWithCategoryNotDeletedAsync();
            return View(articles);
        }
        
        [HttpGet]
        public async Task<IActionResult> DeletedArticles()
        {
            var articles = await articleService.GetAllArticlesWithCategoryDeletedAsync();
            return View(articles);
        }

        
        [HttpGet]
        public async Task<IActionResult> Add()
        {
            var categories = await categoryService.GetAllCategoriesNonDeleted();
            return View(new ArticleAddDTO { Categories = categories });
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(ArticleAddDTO articleAddDTO)
        {
            var map = mapper.Map<Article>(articleAddDTO);
            var result = await validator.ValidateAsync(map);

            var isEditor = User.IsInRole(RoleConsts.Admin) || User.IsInRole(RoleConsts.Moderator);

            if (result.IsValid && ModelState.IsValid)
            {
                await articleService.CreateArticleAsync(articleAddDTO);
                
                Success(isEditor
                    ? $"{articleAddDTO.Title} başlıklı makale yayınlandı."
                    : $"{articleAddDTO.Title} başlıklı makale onaya gönderildi.");
                return RedirectToAction(nameof(Index));
            }

            result.AddToModelState(this.ModelState);

            articleAddDTO.Categories = await categoryService.GetAllCategoriesNonDeleted();
            return View(articleAddDTO);
        }

        [HttpGet]
        public async Task<IActionResult> Update(Guid articleId)
        {
            var article = await articleService.GetArticleWithCategoryNotDeletedAsync(articleId);
            var categories = await categoryService.GetAllCategoriesNonDeleted();

            var articleUpdateDTO = mapper.Map<ArticleUpdateDTO>(article);
            articleUpdateDTO.Categories = categories;

            return View(articleUpdateDTO);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(ArticleUpdateDTO articleUpdateDTO)
        {
            var map = mapper.Map<Article>(articleUpdateDTO);
            var result = await validator.ValidateAsync(map);

            if (result.IsValid && ModelState.IsValid)
            {
                var oldTitle = await articleService.UpdateArticleAsync(articleUpdateDTO);
                var message = oldTitle == articleUpdateDTO.Title
                    ? $"{oldTitle} başlıklı makale başarıyla güncellendi."
                    : $"{oldTitle} başlıklı makale \"{articleUpdateDTO.Title}\" olarak güncellendi.";

                if (!User.IsInRole(RoleConsts.Admin) && !User.IsInRole(RoleConsts.Moderator))
                    message += " Tekrar onaya gönderildi.";

                Success(message);
                return RedirectToAction(nameof(Index));
            }

            result.AddToModelState(this.ModelState);

            articleUpdateDTO.Categories = await categoryService.GetAllCategoriesNonDeleted();
            return View(articleUpdateDTO);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid articleId)
        {
            var title = await articleService.SafeDeleteArticleAsync(articleId);
            Success($"{title} başlıklı makale başarıyla silindi.");
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UndoDelete(Guid articleId)
        {
            var title = await articleService.UndoDeleteArticleAsync(articleId);
            Success($"{title} başlıklı makale başarıyla geri alındı.");
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = RoleConsts.AdminOrModerator)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HardDelete(Guid articleId)
        {

            var (success, message) = await articleService.HardDeleteArticleAsync(articleId);

            if (success)
                toast.AddSuccessToastMessage(message, new ToastrOptions { Title = "Başarılı" });
            else
                toast.AddErrorToastMessage(message, new ToastrOptions { Title = "Silinemedi" });

            return RedirectToAction("DeletedArticles");
        }

        [Authorize(Roles = RoleConsts.AdminOrModerator)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(Guid articleId)
        {
            var (success, message) = await articleService.ApproveArticleAsync(articleId);

            if (success)
                Success(message);
            else
                toast.AddErrorToastMessage(message, new ToastrOptions { Title = "Onaylanamadı" });

            return RedirectToAction(nameof(Index));
        }
    }
}

