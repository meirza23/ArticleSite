using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using YoutubeBlog.Entity.DTOs.Users;
using YoutubeBlog.Entity.Entities;
using YoutubeBlog.Service.Extensions;

namespace YoutubeBlog.Web.Areas.Admin.ViewComponents
{
    public class DashboardHeaderViewComponent : ViewComponent
    {
        private readonly UserManager<AppUser> userManager;
        private readonly IMapper mapper;

        public DashboardHeaderViewComponent(UserManager<AppUser> userManager, IMapper mapper)
        {
            this.userManager = userManager;
            this.mapper = mapper;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var userId = UserClaimsPrincipal.GetLoggedInUserId();

            var user = await userManager.Users
                .Include(u => u.Image)                       // ← görseli beraber getir
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user is null)
                return View(new UserDTO());

            var map = mapper.Map<UserDTO>(user);

            var roles = await userManager.GetRolesAsync(user);
            map.Role = string.Join(", ", roles);
            map.ImageFileName = user.Image?.FileName;        // ← dosya adını aktar

            return View(map);
        }
    }
}
