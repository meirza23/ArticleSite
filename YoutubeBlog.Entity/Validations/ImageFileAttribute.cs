using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace YoutubeBlog.Entity.Validations
{
    public class ImageFileAttribute : ValidationAttribute
    {
        private static readonly string[] allowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
        private const long maxSize = 2 * 1024 * 1024;   // 2 MB

        protected override ValidationResult? IsValid(object? value, ValidationContext context)
        {
            if (value is not IFormFile file)
                return ValidationResult.Success;        // fotoğraf seçilmemiş, sorun değil

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(extension))                              // 1: uzantı izin verilenlerde yoksa
                return new ValidationResult("Sadece JPG, PNG veya WEBP yükleyebilirsiniz.");

            if (file.Length > maxSize)                                // 2: dosya sınırdan büyükse
                return new ValidationResult("Görsel en fazla 2 MB olabilir.");

            return ValidationResult.Success;
        }
    }
}