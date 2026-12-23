using System.ComponentModel.DataAnnotations;

namespace YoutubeBlog.Entity.DTOs.Users
{
    public class UsersLoginDTO
    {
        [Required(ErrorMessage = "E-posta adresi zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Şifre zorunludur.")]
        public string Password { get; set; }
        public bool RememberMe { get; set; }


    }
}
