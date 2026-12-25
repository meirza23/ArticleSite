using System.ComponentModel.DataAnnotations;

public class RegisterDTO
{
    [Required(ErrorMessage = "Ad boş bırakılamaz.")]
    public string FirstName { get; set; }

    [Required(ErrorMessage = "Soyad boş bırakılamaz.")]
    public string LastName { get; set; }

    [Required(ErrorMessage = "E-posta boş bırakılamaz.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta girin.")]
    public string Email { get; set; }

    [Required(ErrorMessage = "Telefon numarası boş bırakılamaz.")]
    public string PhoneNumber { get; set; }

    [Required(ErrorMessage = "Şifre boş bırakılamaz.")]
    public string Password { get; set; }

    [Required(ErrorMessage = "Şifreyi tekrar yazın.")]
    [Compare(nameof(Password), ErrorMessage = "Şifreler uyuşmuyor.")]
    public string ConfirmPassword { get; set; }
}