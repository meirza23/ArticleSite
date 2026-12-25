using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NToastNotify;
using YoutubeBlog.Service.Services.Abstractions;
using YoutubeBlog.Service.Services.Concretes;
using YoutubeBlog.Web.Consts;

namespace YoutubeBlog.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = RoleConsts.AdminOrModerator)]
    public class ImageController : Controller
    {
        private readonly IToastNotification toast;
        private readonly IImageService imageService;

        public ImageController(IToastNotification toastNotification, IImageService imageService)
                {
            this.toast = toastNotification;
            this.imageService = imageService;
        }

        private void Success(string message) => toast.AddSuccessToastMessage(message, new ToastrOptions { Title = "Başarılı" });

        [HttpGet]
        public async Task<IActionResult> Index() 
        {
            var images = await imageService.GetAllImagesAsync();
            return View(images);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HardDelete(Guid imageId)
        {

            var (success, message) = await imageService.HardDeleteImageAsync(imageId);

            if (success)
                toast.AddSuccessToastMessage(message, new ToastrOptions { Title = "Başarılı" });
            else
                toast.AddErrorToastMessage(message, new ToastrOptions { Title = "Silinemedi" });

            return RedirectToAction("Index");
        }
    }
}
