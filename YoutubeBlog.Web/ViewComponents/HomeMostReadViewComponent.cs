using Microsoft.AspNetCore.Mvc;
using YoutubeBlog.Service.Services.Abstractions;

namespace YoutubeBlog.Web.ViewComponents
{
    public class HomeMostReadViewComponent : ViewComponent
    {
        private readonly IArticleService articleService;

        public HomeMostReadViewComponent(IArticleService articleService)
                {
            this.articleService = articleService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var articles = await articleService.GetMostReadArticlesAsync();
            return View(articles);
        }

    }
}
