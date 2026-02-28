using System.ComponentModel.DataAnnotations;

namespace WebApplication4.Models
{
    public class Kullanıcı
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ad Soyad alanı gereklidir.")]
        [MinLength(5, ErrorMessage = "Ad Soyad 5 karakterden az olamaz.")]
        [MaxLength(20, ErrorMessage = "Ad Soyad 20 karakterden fazla olamaz.")]
        public string AdSoyad { get; set; }

        [Required(ErrorMessage = "Kullanıcı Adı zorunludur.")]
        [MinLength(3, ErrorMessage = "Kullanıcı Adı en az 3 karakter olmalıdır.")]
        public string KullanıcıAdı { get; set; }

        [Required(ErrorMessage = "Yaş alanı zorunludur.")]
        [Range(18, 95, ErrorMessage = "Yaş 18 ile 95 arasında olmalıdır.")]
        public int Yaş { get; set; }

        [Required(ErrorMessage = "E-posta zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Şifre zorunludur.")]
        [MinLength(6, ErrorMessage = "Şifre en az 6 karakter olmalıdır.")]
     
        public string Şifre { get; set; }
    }
}
