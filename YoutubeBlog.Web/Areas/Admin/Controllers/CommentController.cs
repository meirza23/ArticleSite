using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NToastNotify;
using YoutubeBlog.Entity.DTOs.Comments;
using YoutubeBlog.Service.Services.Abstractions;
using YoutubeBlog.Web.Consts;

namespace YoutubeBlog.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = RoleConsts.AdminOrModerator)]
    public class CommentController : Controller
    {
        private readonly IToastNotification toast;
        private readonly ICommentService commentService;

        public CommentController(IToastNotification toastNotification,ICommentService commentService)
        {
            this.toast = toastNotification;
            this.commentService = commentService;
        }

        private void Success(string message) => toast.AddSuccessToastMessage(message, new ToastrOptions { Title = "Başarılı" });

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var comments = await commentService.GetAllCommentsAsync();
            return View(comments);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid commentId)
        {
            var (success,message) = await commentService.DeleteCommentAsync(commentId);

            if (success)
            {
                toast.AddSuccessToastMessage(message, new ToastrOptions { Title = "Başarılı" });
            }
            else
                toast.AddErrorToastMessage(message, new ToastrOptions { Title = "Silinemedi" });

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(Guid commentId)
        {
            var (success, message) = await commentService.ApproveCommentAsync(commentId);

            if (success)
                Success(message);
            else
                toast.AddErrorToastMessage(message, new ToastrOptions { Title = "Onaylanamadı" });

            return RedirectToAction(nameof(Index));
        }

    }
}
