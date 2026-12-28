using Microsoft.AspNetCore.Mvc;
using YoutubeBlog.Service.Services.Abstractions;

namespace YoutubeBlog.Web.ViewComponents
{
    public class HomeFavoriteAuthorsViewComponent : ViewComponent
    {
        private readonly IFavoriteService favoriteService;

        public HomeFavoriteAuthorsViewComponent(IFavoriteService favoriteService)
                {
            this.favoriteService = favoriteService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var favorites = await favoriteService.GetFavoriteAuthorsAsync();
            return View(favorites);
        }
    }
}
