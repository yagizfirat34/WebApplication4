using System.ComponentModel.DataAnnotations;

namespace WebApplication4.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Kullanıcı Adı zorunludur.")]
        [Display(Name = "Kullanıcı Adı")]
        public string KullanıcıAdı { get; set; }

        [Required(ErrorMessage = "Şifre zorunludur.")]
        [DataType(DataType.Password)]
        [Display(Name = "Şifre")]
        public string Şifre { get; set; }

        [Display(Name = "Beni Hatırla")]
        public bool BeniHatırla { get; set; }
    }
}
