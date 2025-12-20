# EAGymMvcFrontend

Bu proje, EAGYM (Spor Salonu Yönetim & Randevu Sistemi) için **frontend + MVC klasör yapısı** hazır bir ASP.NET Core MVC iskeletidir.
- DB / Identity / MySQL/SQL Server bağlantısı eklenmedi (sonraki adım)
- Üye/Antrenör giriş + Üye kayıt + Admin giriş + temel sayfalar hazır

## Çalıştırma
1. Terminali proje klasöründe aç
2. `dotnet restore`
3. `dotnet run`
4. Tarayıcıdan: `https://localhost:xxxx` (konsolda yazar)

## Rotalar
- `/` Ana Sayfa
- `/Account/Login` Üye/Antrenör giriş
- `/Account/Register` Üye kayıt
- `/Account/ForgotPassword` Şifre sıfırlama (demo)
- `/Admin/Login` Admin giriş (demo kullanıcı: ogrencinumarasi@sakarya.edu.tr / sau)
- `/Admin/Index` Admin panel (placeholder)
- `/Member/Dashboard` Üye panel (placeholder)
- `/Trainer/Dashboard` Antrenör panel (placeholder)

> Not: Daha önce hazırladığımız tek dosyalık HTML ekranlarını, ilgili Razor View dosyalarının içine taşıyabilirsin.

## Eklenen Frontend Ekranları (Demo)

- Admin
  - /Admin (Admin panel kartları)
  - /Admin/Services (CRUD demo)
  - /Admin/Trainers (CRUD demo)
  - /Admin/Appointments (liste + onay/red)

- Üye
  - /Member/Dashboard
  - /Member/Appointments (liste)
  - /Member/Appointments/Create
  - /Member/Appointments/Details/{id}
  - /Member/AI

- Antrenör
  - /Trainer/Dashboard
  - /Trainer/Appointments (liste)
  - /Trainer/Availability
