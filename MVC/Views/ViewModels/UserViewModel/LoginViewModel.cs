
using System.ComponentModel.DataAnnotations;

namespace MVC.Views.ViewModels.UserViewModel
{
    public class LoginViewModel
    {
        [Required(ErrorMessage="Email boş geçilemez")]
        [EmailAddress(ErrorMessage="Geçersiz email formatı")]
        [Display(Name="Email Adresi")]
        public string? Email { get; set; }

        [Required(ErrorMessage="Parola boş geçilemez")]
        [DataType(DataType.Password)]
        [Display(Name="Parola")]
        public string? Password { get; set; }
    }
}
