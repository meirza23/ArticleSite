using System.Diagnostics;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YoutubeBlog.Data.UnitOfWorks;
using YoutubeBlog.Entity.DTOs.Comments;
using YoutubeBlog.Entity.Entities;
using YoutubeBlog.Service.Services.Abstractions;
using YoutubeBlog.Web.Models;

namespace YoutubeBlog.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger _logger;
        private readonly IFavoriteService favoriteService;
        private readonly ICommentService commentService;
        private readonly IArticleService articleService;
        private readonly IHttpContextAccessor httpContextAccessor;
        private readonly IUnitOfWork unitOfWork;

        public HomeController(ILogger<HomeController> logger, IFavoriteService favoriteService,ICommentService commentService,IArticleService articleService,IHttpContextAccessor httpContextAccessor, IUnitOfWork unitOfWork)
        {
            _logger = logger;
            this.favoriteService = favoriteService;
            this.commentService = commentService;
            this.articleService = articleService;
            this.httpContextAccessor = httpContextAccessor;
            this.unitOfWork = unitOfWork;
        }
        [HttpGet]
        public async Task<IActionResult> Index(Guid? categoryId,Guid? authorId, int currentPage = 1,int pageSize = 3,bool isAscending = false)
        {
            var articles = await articleService.GetAllByPagingAsync(categoryId, authorId ,currentPage,pageSize,isAscending);



            return View(articles);
        }
        [HttpGet]
        public async Task<IActionResult> Search(string keyword, int currentPage = 1, int pageSize = 3, bool isAscending = false) 
        {
            var articles = await articleService.SearchAsync(keyword, currentPage, pageSize, isAscending);



            return View(articles);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [HttpGet]
        public async Task<IActionResult> Detail(Guid id)
        {
            var result = await articleService.GetArticleDetailForVisitorAsync(id);
            if (result is null) return NotFound();
            ViewBag.IsFavorite = User.Identity?.IsAuthenticated == true
            && await favoriteService.IsFavoriteAsync(result.User.Id);

            var ipAddress = httpContextAccessor.HttpContext.Connection.RemoteIpAddress?.MapToIPv4().ToString() ?? "bilinmiyor";
            var visitor = await unitOfWork.GetRepository<Visitor>().GetAsync(x => x.IpAddress == ipAddress);
            if (visitor is null) return View(result);

            // Bu ziyaretçi bu makaleyi daha önce okumuş mu?
            var articleVisitors = await unitOfWork.GetRepository<ArticleVisitor>()
                .GetAllAsync(x => x.ArticleId == id && x.VisitorId == visitor.Id);

            if (articleVisitors.Count == 0)
            {
                var article = await unitOfWork.GetRepository<Article>().GetAsync(x => x.Id == id);
                article.ViewCount += 1;

                await unitOfWork.GetRepository<ArticleVisitor>().AddAsync(new ArticleVisitor(id, visitor.Id));
                await unitOfWork.GetRepository<Article>().UpdateAsync(article);
                await unitOfWork.SaveAsync();

                result.ViewCount += 1;
            }

            return View(result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddComment(CommentAddDTO commentAddDTO)
        {
            var isEditor = User.IsInRole("Admin") || User.IsInRole("Moderator");
            if (ModelState.IsValid)
            {
                await commentService.AddCommentAsync(commentAddDTO);
                TempData["CommentMessage"] = isEditor
    ? "Yorumunuz yayınlandı."
    : "Yorumunuz alındı, onaylandıktan sonra yayınlanacak.";
            }
            else
            {
                TempData["CommentMessage"] = "Yorum boş olamaz ve 1000 karakteri geçemez.";
            }


            return RedirectToAction(nameof(Detail),new {id = commentAddDTO.ArticleId});
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleFavorite(Guid authorId, Guid articleId)
        {
            await favoriteService.ToggleFavoriteAsync(authorId);
            return RedirectToAction(nameof(Detail), new { id = articleId });
        }
    }
}
