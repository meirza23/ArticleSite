using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NToastNotify;
using YoutubeBlog.Entity.DTOs.Users;
using YoutubeBlog.Service.Extensions;
using YoutubeBlog.Service.Services.Abstractions;

namespace YoutubeBlog.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly IUserService userService;
        private readonly IToastNotification toast;

        public ProfileController(IUserService userService, IToastNotification toast)
        {
            this.userService = userService;
            this.toast = toast;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var profile = await userService.GetCurrentUserProfileAsync();

            if (profile is null)
                return NotFound();

            return View(profile);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(UserProfileDTO userProfileDTO)
        {
            if (!ModelState.IsValid)
                return View(userProfileDTO);

            var result = await userService.UpdateCurrentUserProfileAsync(userProfileDTO);

            if (!result.Succeeded)
            {
                result.AddToIdentityModelState(ModelState);
                return View(userProfileDTO);
            }

            toast.AddSuccessToastMessage("Bilgileriniz başarıyla güncellendi.",
                new ToastrOptions { Title = "Başarılı" });

            return RedirectToAction(nameof(Index));
        }
    }
}