using FluentValidation.Results;
using Microsoft.AspNetCore.Identity;
using YoutubeBlog.Entity.DTOs.Users;
using YoutubeBlog.Entity.Entities;

namespace YoutubeBlog.Service.Services.Abstractions
{
    public interface IUserService
    {
        Task<List<UserDTO>> GetAllUsersWithRoleAsync(string? role = null);
        Task<List<AppRole>> GetAllRolesAsync();
        Task<AppUser?> GetAppUserByIdAsync(Guid userId);
        Task<string> GetUserRoleAsync(AppUser user);
        Task<UserUpdateDTO?> GetUserUpdateDTOAsync(Guid userId);

        Task<(IdentityResult identityResult, ValidationResult validationResult)> CreateUserAsync(UserAddDTO userAddDTO);
        Task<(IdentityResult identityResult, ValidationResult validationResult)> UpdateUserAsync(UserUpdateDTO userUpdateDTO);
        Task<IdentityResult> DeleteUserAsync(Guid userId);

        Task<UserProfileDTO?> GetCurrentUserProfileAsync();
        Task<IdentityResult> UpdateCurrentUserProfileAsync(UserProfileDTO userProfileDTO);
        Task<(IdentityResult identityResult, ValidationResult validationResult)> RegisterUserAsync(RegisterDTO registerDTO);
        Task<bool> ConfirmEmailAsync(Guid userId, string token);
        Task SendPasswordResetMailAsync(string email);
        Task<IdentityResult> ResetPasswordAsync(ResetPasswordDTO resetPassword);

    }
}