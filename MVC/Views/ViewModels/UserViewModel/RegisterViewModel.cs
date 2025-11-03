using System.ComponentModel.DataAnnotations;

namespace MVC.Views.ViewModels.UserViewModel
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Kullanıcı adı boş geçilemez!")]
        [Display(Name = "Kullanıcı Adı")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Email boş geçilemez!")]
        [EmailAddress(ErrorMessage = "Email formatında bir değer girin!")]
        [Display(Name = "Eposta")]
        public string Email { get; set; }


        [Required(ErrorMessage = "Şifre boş geçimelez!")]
        [Display(Name = "Şifre")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Şifre(Tekrar) boş geçimelez!")]
        [Compare("Password", ErrorMessage = "Şifreler uyumsuz!")]
        [Display(Name = "Şifre(Tekrar)")]
        public string ConfirmPassword { get; set; }
    }
}
