using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NToastNotify;
using YoutubeBlog.Entity.DTOs.Users;
using YoutubeBlog.Service.Extensions;
using YoutubeBlog.Service.Services.Abstractions;
using YoutubeBlog.Web.Consts;

namespace YoutubeBlog.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = RoleConsts.Admin)]
    public class UserController : Controller
    {
        private readonly IUserService userService;
        private readonly IToastNotification toast;

        public UserController(IUserService userService, IToastNotification toast)
        {
            this.userService = userService;
            this.toast = toast;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? role)
        {
            ViewBag.Roles = await userService.GetAllRolesAsync();
            ViewBag.SelectedRole = role;

            return View(await userService.GetAllUsersWithRoleAsync(role));
        }

        [HttpGet]
        public async Task<IActionResult> Add()
        {
            var roles = await userService.GetAllRolesAsync();
            return View(new UserAddDTO { Roles = roles });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(UserAddDTO userAddDTO)
        {
            var (identityResult, validationResult) = await userService.CreateUserAsync(userAddDTO);

            if (validationResult.IsValid && identityResult.Succeeded)
            {
                Success("Kullanıcı başarıyla eklendi.");
                return RedirectToAction(nameof(Index));
            }

            if (!validationResult.IsValid)
                validationResult.AddToModelState(ModelState);
            else
                identityResult.AddToIdentityModelState(ModelState);

            userAddDTO.Roles = await userService.GetAllRolesAsync();
            return View(userAddDTO);
        }

        [HttpGet]
        public async Task<IActionResult> Update(Guid userId)
        {
            var map = await userService.GetUserUpdateDTOAsync(userId);

            if (map is null)
                return NotFound();

            return View(map);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(UserUpdateDTO userUpdateDTO)
        {
            var (identityResult, validationResult) = await userService.UpdateUserAsync(userUpdateDTO);

            if (validationResult.IsValid && identityResult.Succeeded)
            {
                Success("Kullanıcı başarıyla güncellendi.");
                return RedirectToAction(nameof(Index));
            }

            if (!validationResult.IsValid)
                validationResult.AddToModelState(ModelState);
            else
                identityResult.AddToIdentityModelState(ModelState);

            userUpdateDTO.Roles = await userService.GetAllRolesAsync();
            return View(userUpdateDTO);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid userId)
        {
            var result = await userService.DeleteUserAsync(userId);

            if (result.Succeeded)
                Success("Kullanıcı başarıyla silindi.");
            else
                Error(result.Errors.First().Description);

            return RedirectToAction(nameof(Index));
        }

        private void Success(string message)
            => toast.AddSuccessToastMessage(message, new ToastrOptions { Title = "Başarılı" });

        private void Error(string message)
            => toast.AddErrorToastMessage(message, new ToastrOptions { Title = "Hata" });
    }
}