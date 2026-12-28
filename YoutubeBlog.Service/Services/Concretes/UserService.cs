
using System.Data;
using System.Net;
using AutoMapper;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using YoutubeBlog.Data.UnitOfWorks;
using YoutubeBlog.Entity.DTOs.Users;
using YoutubeBlog.Entity.Entities;
using YoutubeBlog.Entity.Enums;
using YoutubeBlog.Service.Extensions;
using YoutubeBlog.Service.Helpers.Images;
using YoutubeBlog.Service.Services.Abstractions;

namespace YoutubeBlog.Service.Services.Concretes
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;
        private readonly UserManager<AppUser> userManager;
        private readonly RoleManager<AppRole> roleManager;
        private readonly SignInManager<AppUser> signInManager;
        private readonly IImageHelper imageHelper;
        private readonly IValidator<AppUser> validator;
        private readonly IHttpContextAccessor httpContextAccessor;
        private readonly IMailService mailService;
        private readonly LinkGenerator linkGenerator;

        public UserService(IUnitOfWork unitOfWork,
                           IMapper mapper,
                           UserManager<AppUser> userManager,
                           RoleManager<AppRole> roleManager,
                           SignInManager<AppUser> signInManager,
                           IImageHelper imageHelper,
                           IValidator<AppUser> validator,
                           IHttpContextAccessor httpContextAccessor,
                           IMailService mailService,
                           LinkGenerator linkGenerator)
        {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
            this.userManager = userManager;
            this.roleManager = roleManager;
            this.signInManager = signInManager;
            this.imageHelper = imageHelper;
            this.validator = validator;
            this.httpContextAccessor = httpContextAccessor;
            this.mailService = mailService;
            this.linkGenerator = linkGenerator;
        }


        public async Task<List<UserDTO>> GetAllUsersWithRoleAsync(string? role = null)
        {
            var users = string.IsNullOrEmpty(role)
        ? await userManager.Users.ToListAsync()
        : (await userManager.GetUsersInRoleAsync(role)).ToList();
            var map = mapper.Map<List<UserDTO>>(users);

            for (int i = 0; i < users.Count; i++)
                map[i].Role = await GetUserRoleAsync(users[i]);

            return map;
        }

        public async Task<List<AppRole>> GetAllRolesAsync()
            => await roleManager.Roles.ToListAsync();

        public async Task<AppUser?> GetAppUserByIdAsync(Guid userId)
            => await userManager.FindByIdAsync(userId.ToString());

        public async Task<string> GetUserRoleAsync(AppUser user)
        {
            var roles = await userManager.GetRolesAsync(user);
            return string.Join(", ", roles);
        }

        public async Task<UserUpdateDTO?> GetUserUpdateDTOAsync(Guid userId)
        {
            var user = await GetAppUserByIdAsync(userId);

            if (user is null)
                return null;

            var map = mapper.Map<UserUpdateDTO>(user);

            var userRoles = await userManager.GetRolesAsync(user);

            if (userRoles.Count > 0)
            {
                var currentRole = await roleManager.FindByNameAsync(userRoles.First());

                if (currentRole is not null)
                    map.RoleId = currentRole.Id;
            }

            map.Roles = await GetAllRolesAsync();

            

            return map;
        }


        public async Task<(IdentityResult identityResult, ValidationResult validationResult)> CreateUserAsync(UserAddDTO userAddDTO)
        {
            var user = mapper.Map<AppUser>(userAddDTO);
            user.UserName = userAddDTO.Email;
            user.EmailConfirmed = true;

            var validation = await validator.ValidateAsync(user);

            if (!validation.IsValid)
                return (IdentityResult.Failed(), validation);

            var password = string.IsNullOrEmpty(userAddDTO.Password) ? "" : userAddDTO.Password;
            var result = await userManager.CreateAsync(user, password);

            if (result.Succeeded)
                await AssignRoleAsync(user, userAddDTO.RoleId);

            return (result, validation);
        }

        public async Task<(IdentityResult identityResult, ValidationResult validationResult)> RegisterUserAsync(RegisterDTO registerDTO)
        {
            var user = mapper.Map<AppUser>(registerDTO);
            user.UserName = registerDTO.Email;

            var validation = await validator.ValidateAsync(user);

            if (!validation.IsValid)
                return (IdentityResult.Failed(), validation);

            

            var result = await userManager.CreateAsync(user, registerDTO.Password);

            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(user, "User");

                try
                {
                    await SendConfirmationMailAsync(user);
                }
                catch
                {
                    await userManager.DeleteAsync(user);
                    return (Fail("Doğrulama maili gönderilemedi, lütfen tekrar deneyin."), validation);
                }
            }


            return (result, validation);

        }

        private async Task SendConfirmationMailAsync(AppUser user)
        {
            var token = await userManager.GenerateEmailConfirmationTokenAsync(user);

            var link = linkGenerator.GetUriByAction(
                httpContextAccessor.HttpContext,
                action: "ConfirmEmail",
                controller: "Auth",
                values: new { area = "Admin", userId = user.Id, token = token });

            var body = $"<p>Merhaba {WebUtility.HtmlEncode(user.FirstName)},</p><p>Hesabını doğrulamak için <a href=\"{link}\">buraya tıkla</a>.</p>";

            await mailService.SendAsync(user.Email, "E-posta Doğrulama", body);
        }

        public async Task SendPasswordResetMailAsync(string email)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user == null)
                return;
            var token = await userManager.GeneratePasswordResetTokenAsync(user);

            var link = linkGenerator.GetUriByAction(
                httpContextAccessor.HttpContext,
                action: "ResetPassword",
                controller: "Auth",
                values: new { area = "Admin", userId = user.Id, token = token});
            var body = $"<p>Merhaba {WebUtility.HtmlEncode(user.FirstName)},</p>" +
           $"<p>Şifreni sıfırlamak için <a href=\"{link}\">buraya tıkla</a>.</p>" +
           "<p>Bu isteği sen yapmadıysan bu maili dikkate alma, şifren değişmez.</p>";

            await mailService.SendAsync(email, "Şifre Sıfırlama", body);
        }

        public async Task<bool> ConfirmEmailAsync(Guid userId, string token)
        {
            var user = await userManager.FindByIdAsync(userId.ToString());

            if (user == null)
                return false;

            var result = await userManager.ConfirmEmailAsync(user, token);

            return result.Succeeded;
        }

        public async Task<IdentityResult> ResetPasswordAsync(ResetPasswordDTO resetPassword)
        {
            var user = await userManager.FindByIdAsync(resetPassword.UserId.ToString());

            if (user == null)
                return IdentityResult.Failed(new IdentityError { Description = "Link geçersiz." });

            return await userManager.ResetPasswordAsync(user, resetPassword.Token, resetPassword.Password);
        }

        public async Task<(IdentityResult identityResult, ValidationResult validationResult)>
            UpdateUserAsync(UserUpdateDTO userUpdateDTO)
        {
            var user = await GetAppUserByIdAsync(userUpdateDTO.Id);

            if (user is null)
                return (Fail("Kullanıcı bulunamadı."), new ValidationResult());

            var oldRole = (await userManager.GetRolesAsync(user)).FirstOrDefault();

            mapper.Map(userUpdateDTO, user);
            user.UserName = userUpdateDTO.Email;

            var validation = await validator.ValidateAsync(user);

            if (!validation.IsValid)
                return (IdentityResult.Failed(), validation);

            user.SecurityStamp = Guid.NewGuid().ToString();

            var result = await userManager.UpdateAsync(user);

            if (result.Succeeded)
            {
                if (oldRole is not null)
                    await userManager.RemoveFromRoleAsync(user, oldRole);

                await AssignRoleAsync(user, userUpdateDTO.RoleId);
            }

            if (!string.IsNullOrEmpty(userUpdateDTO.NewPassword))
            {
                var token = await userManager.GeneratePasswordResetTokenAsync(user);
                var passResult = await userManager.ResetPasswordAsync(user, token, userUpdateDTO.NewPassword);

                if (!passResult.Succeeded)
                    return (passResult, new ValidationResult());
            }

            return (result, validation);
        }

        public async Task<IdentityResult> DeleteUserAsync(Guid userId)
        {
            var user = await GetAppUserByIdAsync(userId);

            if (user is null)
                return Fail("Kullanıcı bulunamadı.");

            if (httpContextAccessor.HttpContext.User.GetLoggedInUserId() == userId)
                return Fail("Kendi hesabınızı silemezsiniz.");

            var favorites = await unitOfWork.GetRepository<FavoriteAuthor>()
            .GetAllAsync(x => x.AuthorId == userId);

            foreach (var favorite in favorites)
                await unitOfWork.GetRepository<FavoriteAuthor>().DeleteAsync(favorite);

            await unitOfWork.SaveAsync();

            return await userManager.DeleteAsync(user);
        }

        public async Task<UserProfileDTO?> GetCurrentUserProfileAsync()
        {
            var user = await GetCurrentUserAsync();

            if (user is null)
                return null;

            var map = mapper.Map<UserProfileDTO>(user);
            map.ImageFileName = await GetImageFileNameAsync(user.ImageId);

            return map;
        }

        public async Task<IdentityResult> UpdateCurrentUserProfileAsync(UserProfileDTO userProfileDTO)
        {
            var user = await GetCurrentUserAsync();

            if (user is null)
                return Fail("Kullanıcı bulunamadı.");

             var isVerified = await userManager.CheckPasswordAsync(user, userProfileDTO.CurrentPassword);

            if (!isVerified)
                return Fail("Mevcut şifreniz hatalı.");

            if (!string.IsNullOrEmpty(userProfileDTO.NewPassword))
            {
                var passResult = await userManager.ChangePasswordAsync(
                    user, userProfileDTO.CurrentPassword, userProfileDTO.NewPassword);

                if (!passResult.Succeeded)
                    return passResult;
            }

            if (userProfileDTO.Photo is not null)
            {
                var imageUpload = await imageHelper.Upload(
                    $"{userProfileDTO.FirstName}{userProfileDTO.LastName}",
                    userProfileDTO.Photo,
                    ImageType.User);

                Image image = new(imageUpload.FullName, userProfileDTO.Photo.ContentType, userProfileDTO.Email);

                await unitOfWork.GetRepository<Image>().AddAsync(image);
                await unitOfWork.SaveAsync();

                user.ImageId = image.Id;
            }

            user.FirstName = userProfileDTO.FirstName;
            user.LastName = userProfileDTO.LastName;
            user.PhoneNumber = userProfileDTO.PhoneNumber;

            var result = await userManager.UpdateAsync(user);

            if (result.Succeeded)
                await signInManager.RefreshSignInAsync(user);

            return result;
        }


        private async Task<AppUser?> GetCurrentUserAsync()
        {
            var principal = httpContextAccessor.HttpContext?.User;

            if (principal is null)
                return null;

            return await userManager.GetUserAsync(principal);
        }

        private async Task<string?> GetImageFileNameAsync(Guid? imageId)
        {
            if (imageId is null)
                return null;

            var image = await unitOfWork.GetRepository<Image>().GetByGuidAsync(imageId.Value);
            return image?.FileName;
        }

        private async Task AssignRoleAsync(AppUser user, Guid roleId)
        {
            var role = await roleManager.FindByIdAsync(roleId.ToString());

            if (role is not null && role.Name is not null)
                await userManager.AddToRoleAsync(user, role.Name);
        }

        private static IdentityResult Fail(string message)
            => IdentityResult.Failed(new IdentityError { Description = message });

       
    }
}