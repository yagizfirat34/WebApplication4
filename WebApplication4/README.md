# 🎯 ASP.NET Core Kayıt & Giriş Sistemi

<div align="center">

![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-8.0-purple?style=for-the-badge&logo=.net)
![C#](https://img.shields.io/badge/C%23-12.0-blue?style=for-the-badge&logo=csharp)
![License](https://img.shields.io/badge/License-MIT-green?style=for-the-badge)

**Modern ve Profesyonel Kullanıcı Yönetim Sistemi**

[Özellikler](#-özellikler) • [Kurulum](#-kurulum) • [Kullanım](#-kullanım) • [Ekran Görüntüleri](#-ekran-görüntüleri)

</div>

---

## 📋 İçindekiler

- [Proje Hakkında](#-proje-hakkında)
- [Özellikler](#-özellikler)
- [Teknolojiler](#-teknolojiler)
- [Kurulum](#-kurulum)
- [Kullanım](#-kullanım)
- [Proje Yapısı](#-proje-yapısı)
- [Ekran Görüntüleri](#-ekran-görüntüleri)
- [Katkıda Bulunma](#-katkıda-bulunma)

---

## 🚀 Proje Hakkında

Bu proje, **ASP.NET Core 8.0** ile geliştirilmiş modern bir kullanıcı kayıt ve giriş sistemidir. Gradient tasarımlar, animasyonlar ve responsive yapısıyla kullanıcı dostu bir deneyim sunar.

### ✨ Neden Bu Proje?

- 🎨 **Modern UI/UX** - Gradient renkler ve smooth animasyonlar
- 📱 **Responsive** - Tüm cihazlarda mükemmel görünüm
- ✅ **Validation** - Güçlü form doğrulama sistemi
- 🔐 **Güvenli** - Session tabanlı oturum yönetimi
- 🚀 **Hızlı** - In-memory veri saklama

---

## 🎯 Özellikler

### 📝 Kayıt Sistemi
- ✅ Ad Soyad validasyonu (5-50 karakter)
- ✅ Kullanıcı adı kontrolü (min 3 karakter)
- ✅ Yaş doğrulama (18-95 arası)
- ✅ E-posta format kontrolü
- ✅ Şifre güvenlik kontrolü (min 6 karakter)
- ✅ Şifre eşleşme kontrolü
- ✅ Tekil kullanıcı adı ve e-posta kontrolü

### 🔐 Giriş Sistemi
- ✅ Kullanıcı adı ve şifre doğrulama
- ✅ "Beni Hatırla" özelliği
- ✅ Session yönetimi (30 dakika)
- ✅ Başarılı kayıt bildirimi
- ✅ Hata mesajları

### 🎉 Hoşgeldin Sayfası
- ✅ Kullanıcı bilgileri gösterimi
- ✅ Giriş tarihi ve saati
- ✅ Canlı saat gösterimi
- ✅ İstatistik kartları
- ✅ Çıkış yapma özelliği

---

## 🛠️ Teknolojiler

| Teknoloji | Versiyon | Açıklama |
|-----------|----------|----------|
| **ASP.NET Core** | 8.0 | Web framework |
| **C#** | 12.0 | Programlama dili |
| **MVC Pattern** | - | Mimari yapı |
| **Session** | - | Oturum yönetimi |
| **Data Annotations** | - | Validation |
| **HTML5/CSS3** | - | Frontend |

---

## 📦 Kurulum

### Gereksinimler

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Visual Studio 2022 veya VS Code
- Git

### Adımlar

```bash
# 1. Projeyi klonlayın
git clone https://github.com/kullaniciadi/WebApplication4.git

# 2. Proje dizinine gidin
cd WebApplication4/WebApplication4

# 3. Bağımlılıkları yükleyin
dotnet restore

# 4. Projeyi çalıştırın
dotnet run
```

Tarayıcınızda `https://localhost:5001` adresine gidin.

---

## 💻 Kullanım

### 1️⃣ Kayıt Olma

1. Uygulama açıldığında giriş sayfası görünür
2. "Kayıt Ol" linkine tıklayın
3. Formu doldurun:
   - Ad Soyad (5-50 karakter)
   - Kullanıcı Adı (min 3 karakter)
   - Yaş (18-95)
   - E-posta (geçerli format)
   - Şifre (min 6 karakter)
   - Şifre Tekrar
4. "Kayıt Ol" butonuna tıklayın
5. Başarılı mesajı ile giriş sayfasına yönlendirilirsiniz

### 2️⃣ Giriş Yapma

1. Kullanıcı adınızı girin
2. Şifrenizi girin
3. İsterseniz "Beni Hatırla" seçeneğini işaretleyin
4. "Giriş Yap" butonuna tıklayın
5. Hoşgeldin sayfasına yönlendirilirsiniz

### 3️⃣ Çıkış Yapma

- Hoşgeldin sayfasında "Çıkış Yap" butonuna tıklayın
- Session temizlenir ve giriş sayfasına dönersiniz

---

## 📁 Proje Yapısı

```
WebApplication4/
│
├── Controllers/
│   ├── AccountController.cs      # Kayıt/Giriş/Çıkış işlemleri
│   ├── HomeController.cs         # Ana sayfa
│   └── KullanıcıController.cs    # Kullanıcı işlemleri
│
├── Models/
│   ├── Kullanıcı.cs             # Kullanıcı entity
│   ├── RegisterViewModel.cs     # Kayıt formu modeli
│   ├── LoginViewModel.cs        # Giriş formu modeli
│   ├── UserStore.cs             # Static kullanıcı deposu
│   └── ErrorViewModel.cs        # Hata modeli
│
├── Views/
│   ├── Account/
│   │   ├── Register.cshtml      # Kayıt sayfası
│   │   ├── Login.cshtml         # Giriş sayfası
│   │   └── Welcome.cshtml       # Hoşgeldin sayfası
│   ├── Home/
│   └── Shared/
│
├── wwwroot/                     # Static dosyalar
├── Program.cs                   # Uygulama başlangıç
└── appsettings.json            # Yapılandırma
```

---

## 🎨 Ekran Görüntüleri

### 🔐 Giriş Sayfası
```
┌─────────────────────────────────┐
│          🔐 Giriş Yap          │
│   Hesabınıza giriş yapın      │
│                                 │
│  Kullanıcı Adı: [________]     │
│  Şifre:         [________]     │
│  ☐ Beni Hatırla                │
│                                 │
│     [    Giriş Yap    ]        │
│                                 │
│  Hesabınız yok mu? Kayıt Ol   │
└─────────────────────────────────┘
```

### 🎯 Kayıt Sayfası
```
┌─────────────────────────────────┐
│          🎯 Kayıt Ol           │
│  Hesap oluşturmak için...     │
│                                 │
│  Ad Soyad:      [________]     │
│  Kullanıcı Adı: [___] Yaş:[__] │
│  E-posta:       [________]     │
│  Şifre:         [________]     │
│  Şifre Tekrar:  [________]     │
│                                 │
│     [     Kayıt Ol     ]       │
│                                 │
│  Zaten hesabınız var mı?       │
│         Giriş Yap              │
└─────────────────────────────────┘
```

### 🎉 Hoşgeldin Sayfası
```
┌─────────────────────────────────┐
│           🎉                    │
│       Hoşgeldiniz!             │
│      Merhaba, Ahmet Yılmaz     │
│                                 │
│  ┌───┐ ┌───┐ ┌───┐            │
│  │ 28│ │15:│ │ ✓ │            │
│  │Gün│ │30 │ │Akt│            │
│  └───┘ └───┘ └───┘            │
│                                 │
│  👤 Kullanıcı: ahmet123        │
│  📅 Tarih: 28 Şubat 2026       │
│  🕐 Saat: 15:30:45             │
│                                 │
│  [🏠 Ana Sayfa] [🚪 Çıkış]    │
└─────────────────────────────────┘
```

---

## 🎨 Tasarım Özellikleri

### Renkler
- **Primary Gradient:** `#667eea → #764ba2`
- **Success Gradient:** `#11998e → #38ef7d`
- **Danger Gradient:** `#f093fb → #f5576c`

### Animasyonlar
- ✨ Slide-in (Kayıt sayfası)
- ✨ Fade-in (Giriş sayfası)
- ✨ Zoom-in (Hoşgeldin sayfası)
- ✨ Bounce (İkonlar)
- ✨ Hover efektleri

### Responsive Breakpoints
- 📱 Mobile: `< 600px`
- 💻 Desktop: `> 600px`

---

## 🔒 Güvenlik

- ✅ Session tabanlı kimlik doğrulama
- ✅ HttpOnly cookie kullanımı
- ✅ HTTPS yönlendirmesi
- ✅ XSS koruması
- ✅ CSRF token desteği
- ⚠️ **Not:** Şifreler hash'lenmemiştir (demo amaçlı)

---

## 📊 Validation Kuralları

| Alan | Kural | Hata Mesajı |
|------|-------|-------------|
| Ad Soyad | 5-50 karakter | "Ad Soyad 5 karakterden az olamaz" |
| Kullanıcı Adı | Min 3 karakter | "Kullanıcı Adı en az 3 karakter olmalıdır" |
| Yaş | 18-95 arası | "Yaş 18 ile 95 arasında olmalıdır" |
| E-posta | Geçerli format | "Geçerli bir e-posta giriniz" |
| Şifre | Min 6 karakter | "Şifre en az 6 karakter olmalıdır" |
| Şifre Tekrar | Eşleşmeli | "Şifreler eşleşmiyor" |

---

## 🚀 Gelecek Özellikler

- [ ] Veritabanı entegrasyonu (Entity Framework Core)
- [ ] Şifre hash'leme (BCrypt)
- [ ] E-posta doğrulama
- [ ] Şifremi unuttum özelliği
- [ ] Profil düzenleme
- [ ] Kullanıcı rolleri
- [ ] 2FA (Two-Factor Authentication)
- [ ] OAuth entegrasyonu (Google, Facebook)

---

## 🤝 Katkıda Bulunma

Katkılarınızı bekliyoruz! 

1. Fork yapın
2. Feature branch oluşturun (`git checkout -b feature/AmazingFeature`)
3. Commit yapın (`git commit -m 'Add some AmazingFeature'`)
4. Push edin (`git push origin feature/AmazingFeature`)
5. Pull Request açın

---

## 📝 Lisans

Bu proje MIT lisansı altında lisanslanmıştır. Detaylar için [LICENSE](LICENSE) dosyasına bakın.

---

## 👨‍💻 Geliştirici

**Sabri**

- GitHub: [@kullaniciadi](https://github.com/kullaniciadi)
- Email: ornek@email.com

---

## 🙏 Teşekkürler

Bu projeyi kullandığınız için teşekkürler! ⭐ vermeyi unutmayın!

---

<div align="center">

**[⬆ Başa Dön](#-aspnet-core-kayıt--giriş-sistemi)**

Made with ❤️ using ASP.NET Core

</div>
