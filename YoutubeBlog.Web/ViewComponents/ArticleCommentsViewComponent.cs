using Microsoft.AspNetCore.Mvc;
using YoutubeBlog.Service.Services.Abstractions;
using YoutubeBlog.Service.Services.Concretes;

namespace YoutubeBlog.Web.ViewComponents
{
    public class ArticleCommentsViewComponent : ViewComponent
    {
        private readonly ICommentService commentService;

        public ArticleCommentsViewComponent(ICommentService commentService)
                {
            this.commentService = commentService;
        }

        public async Task<IViewComponentResult> InvokeAsync(Guid articleId)
        {
            ViewBag.ArticleId = articleId;
            var comments = await commentService.GetApprovedCommentsAsync(articleId);
            return View(comments);
        }

    }
}
