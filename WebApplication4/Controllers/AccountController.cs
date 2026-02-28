using Microsoft.AspNetCore.Mvc;
using WebApplication4.Models;

namespace WebApplication4.Controllers
{
    public class AccountController : Controller
    {
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var kullanıcı = new Kullanıcı
                {
                    AdSoyad = model.AdSoyad,
                    KullanıcıAdı = model.KullanıcıAdı,
                    Yaş = model.Yaş,
                    Email = model.Email,
                    Şifre = model.Şifre
                };

                if (UserStore.AddUser(kullanıcı))
                {
                    TempData["SuccessMessage"] = "Kayıt başarılı! Şimdi giriş yapabilirsiniz.";
                    return RedirectToAction("Login");
                }
                else
                {
                    ModelState.AddModelError("", "Bu kullanıcı adı veya e-posta zaten kullanılıyor.");
                }
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var kullanıcı = UserStore.ValidateUser(model.KullanıcıAdı, model.Şifre);

                if (kullanıcı != null)
                {
                    HttpContext.Session.SetString("KullanıcıAdı", kullanıcı.KullanıcıAdı);
                    HttpContext.Session.SetString("AdSoyad", kullanıcı.AdSoyad);
                    HttpContext.Session.SetInt32("KullanıcıId", kullanıcı.Id);

                    return RedirectToAction("Welcome");
                }
                else
                {
                    ModelState.AddModelError("", "Kullanıcı adı veya şifre hatalı.");
                }
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult Welcome()
        {
            var kullanıcıAdı = HttpContext.Session.GetString("KullanıcıAdı");
            
            if (string.IsNullOrEmpty(kullanıcıAdı))
            {
                return RedirectToAction("Login");
            }

            ViewBag.KullanıcıAdı = kullanıcıAdı;
            ViewBag.AdSoyad = HttpContext.Session.GetString("AdSoyad");

            return View();
        }

        [HttpPost]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
