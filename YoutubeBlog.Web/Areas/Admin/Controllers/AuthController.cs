using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using YoutubeBlog.Entity.DTOs.Users;
using YoutubeBlog.Entity.Entities;
using YoutubeBlog.Service.Extensions;
using YoutubeBlog.Service.Services.Abstractions;
using YoutubeBlog.Service.Services.Concretes;

namespace YoutubeBlog.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AuthController : Controller
    {
        private readonly UserManager<AppUser> userManager;
        private readonly SignInManager<AppUser> signInManager;
        private readonly IUserService userService;

        public AuthController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager,IUserService userService)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
            this.userService = userService;
        }
        [HttpGet]

        public IActionResult Login()
        {
            return View();
        }
        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(UsersLoginDTO userLoginDTO)
        {
            if (!ModelState.IsValid)
                return View(userLoginDTO);

            var user = await userManager.FindByEmailAsync(userLoginDTO.Email);

            if (user == null)
            {
                ModelState.AddModelError("", "E-posta veya şifre hatalı.");
                return View(userLoginDTO);
            }

            var result = await signInManager.PasswordSignInAsync(user, userLoginDTO.Password, userLoginDTO.RememberMe, lockoutOnFailure: false);

            if (result.Succeeded)
                return RedirectToAction("Index", "Home", new { Area = "Admin" });

            ModelState.AddModelError("", result.IsNotAllowed ? "Giriş yapmadan önce e-postanı doğrulamalısın." : "E-posta veya şifre hatalı.");

            return View(userLoginDTO);
        }
        [AllowAnonymous]
        [HttpGet]
        public IActionResult Register() => View(new RegisterDTO());

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterDTO registerDTO)
        {
            if (!ModelState.IsValid)
                return View(registerDTO);

            var (identityResult, validationResult) = await userService.RegisterUserAsync(registerDTO);

            if (identityResult.Succeeded)                         
            {
                TempData["RegisterMessage"] = "Kaydınız oluşturuldu. Giriş yapabilmek için e-postanıza gönderdiğimiz linke tıklayın.";
                return RedirectToAction("Login");                   
            }

            validationResult.AddToModelState(ModelState);
            identityResult.AddToIdentityModelState(ModelState);

            return View(registerDTO);
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await signInManager.SignOutAsync();
            return RedirectToAction("Login", "Auth", new { Area = "Admin" });
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> ConfirmEmail(Guid userId, string token)
        {
            var success = await userService.ConfirmEmailAsync(userId,token);  

            TempData["RegisterMessage"] = success ? "E-postanız başarı ile doğrulandı" : "E-postanız doğrulanamadı";       

            return RedirectToAction("Login");                                                      
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult ForgotPassword() => View(new ForgotPasswordDTO());

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordDTO forgotPasswordDTO)
        {
            if (!ModelState.IsValid)
                return View(forgotPasswordDTO);

            await userService.SendPasswordResetMailAsync(forgotPasswordDTO.Email);

            TempData["RegisterMessage"] = "Bu e-posta adresi kayıtlıysa şifre sıfırlama linki gönderilecektir.";
            
            return RedirectToAction("Login");
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult ResetPassword(Guid userId,string token) => View(new ResetPasswordDTO { UserId = userId, Token = token});

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordDTO resetPasswordDTO)
        {
            if (!ModelState.IsValid)
            {
                return View(resetPasswordDTO);
            }
            var result = await userService.ResetPasswordAsync(resetPasswordDTO);

            if (result.Succeeded) 
            {
                TempData["RegisterMessage"] = "Şifreniz başarılı bir şekilde sıfırlanmıştır.";
                return RedirectToAction("Login");
            }

            result.AddToIdentityModelState(ModelState);
            return View(resetPasswordDTO);
            
        }

    }
}
