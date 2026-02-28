using System.ComponentModel.DataAnnotations;

namespace WebApplication4.Models
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Ad Soyad alanı gereklidir.")]
        [MinLength(5, ErrorMessage = "Ad Soyad 5 karakterden az olamaz.")]
        [MaxLength(50, ErrorMessage = "Ad Soyad 50 karakterden fazla olamaz.")]
        [Display(Name = "Ad Soyad")]
        public string AdSoyad { get; set; }

        [Required(ErrorMessage = "Kullanıcı Adı zorunludur.")]
        [MinLength(3, ErrorMessage = "Kullanıcı Adı en az 3 karakter olmalıdır.")]
        [Display(Name = "Kullanıcı Adı")]
        public string KullanıcıAdı { get; set; }

        [Required(ErrorMessage = "Yaş alanı zorunludur.")]
        [Range(18, 95, ErrorMessage = "Yaş 18 ile 95 arasında olmalıdır.")]
        [Display(Name = "Yaş")]
        public int Yaş { get; set; }

        [Required(ErrorMessage = "E-posta zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz.")]
        [Display(Name = "E-posta")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Şifre zorunludur.")]
        [MinLength(6, ErrorMessage = "Şifre en az 6 karakter olmalıdır.")]
        [DataType(DataType.Password)]
        [Display(Name = "Şifre")]
        public string Şifre { get; set; }

        [Required(ErrorMessage = "Şifre tekrarı zorunludur.")]
        [DataType(DataType.Password)]
        [Compare("Şifre", ErrorMessage = "Şifreler eşleşmiyor.")]
        [Display(Name = "Şifre Tekrar")]
        public string ŞifreTekrar { get; set; }
    }
}
