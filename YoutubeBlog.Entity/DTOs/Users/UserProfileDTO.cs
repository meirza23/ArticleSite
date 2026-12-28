using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using YoutubeBlog.Entity.Validations;

namespace YoutubeBlog.Entity.DTOs.Users
{
    public class UserProfileDTO
    {
        [Required(ErrorMessage = "Ad alanı boş bırakılamaz.")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Soyad alanı boş bırakılamaz.")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "E-posta alanı boş bırakılamaz.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
        public string Email { get; set; }

        [Phone(ErrorMessage = "Geçerli bir telefon numarası giriniz.")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Değişiklikleri kaydetmek için mevcut şifrenizi girmelisiniz.")]
        [DataType(DataType.Password)]
        public string CurrentPassword { get; set; }

        [MinLength(6, ErrorMessage = "Yeni şifre en az 6 karakter olmalıdır.")]
        [DataType(DataType.Password)]
        public string? NewPassword { get; set; }
        [ImageFile]
        public IFormFile? Photo { get; set; }

        public string? ImageFileName { get; set; }
    }
}