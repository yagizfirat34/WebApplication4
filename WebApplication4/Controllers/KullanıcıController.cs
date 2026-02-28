using Microsoft.AspNetCore.Mvc;
using WebApplication4.Models;

namespace WebApplication4.Controllers
{
    public class KullanıcıController : Controller
    {
        List<Kullanıcı> kullanıcılar = new List<Kullanıcı>();

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(Kullanıcı kullanıcı)
        {
            if (ModelState.IsValid) // Eğer modeldeki kurallara (MinLength vb.) uyuyorsa
            {
                kullanıcılar.Add(kullanıcı);
                return Content("Kayıt Başarılı!"); // Veya başka bir sayfaya yönlendir
            }

            // Eğer hata varsa, sayfayı hatalarla birlikte geri yükle
            return View(kullanıcı);
        }
    }
}
