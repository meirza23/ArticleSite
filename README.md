# ArticleSite

ASP.NET Core MVC ile geliştirilmiş, katmanlı mimariye sahip blog uygulaması. Ziyaretçilerin makaleleri okuyup arayabildiği bir site ile makale, kategori ve kullanıcıların yönetildiği bir yönetim panelinden oluşur.

## Özellikler

**Ziyaretçi sitesi**

- Sayfalama ile makale listeleme
- Başlık, içerik ve kategori adında arama
- Kategoriye göre filtreleme
- Makale detay sayfası
- Ziyaretçi bazlı okunma sayısı (aynı ziyaretçi bir makale için bir kez sayılır)

**Yönetim paneli**

- Makale ekleme, güncelleme, silme ve görsel yükleme
- Kategori yönetimi, makale eklerken sayfadan ayrılmadan kategori oluşturma
- Çöp kutusu: silinen kayıtları listeleme ve geri alma
- Kullanıcı yönetimi ve rol atama
- Profil bilgisi, şifre ve fotoğraf güncelleme
- Aylık makale grafiği, toplam makale ve kategori sayıları

## Roller

| Rol | Yetki |
| --- | --- |
| Admin | Tüm işlemler ve kullanıcı yönetimi |
| Moderator | Tüm makaleler ve kategoriler |
| User | Yalnızca kendi makaleleri ve profili |

## Kullanılan Teknolojiler

- .NET 10, ASP.NET Core MVC
- Entity Framework Core, SQL Server (LocalDB)
- ASP.NET Core Identity
- AutoMapper, FluentValidation, NToastNotify
- Bootstrap, jQuery, ApexCharts

## Proje Yapısı

| Proje | Görevi |
| --- | --- |
| `YoutubeBlog.Core` | Ortak temel sınıflar |
| `YoutubeBlog.Entity` | Entity'ler, DTO'lar, enum'lar |
| `YoutubeBlog.Data` | DbContext, mapping, migration, repository, unit of work |
| `YoutubeBlog.Service` | İş kuralları, doğrulama, AutoMapper profilleri |
| `YoutubeBlog.Web` | Controller, view, filter, view component |

## Kurulum

Gerekenler: .NET 10 SDK, SQL Server veya LocalDB, Visual Studio.

1. Projeyi indirin:

   ```bash
   git clone https://github.com/KULLANICI_ADIN/ArticleSite.git
   ```

2. `YoutubeBlog.Web/appsettings.json` içindeki bağlantı cümlesini kendi veritabanınıza göre düzenleyin.

3. Package Manager Console'da Default project olarak `YoutubeBlog.Data` seçin ve veritabanını oluşturun:

   ```powershell
   Update-Database
   ```

4. `YoutubeBlog.Web` projesini başlangıç projesi yapıp çalıştırın.

Yönetim paneli `/Admin` adresindedir ve giriş gerektirir.

## Kaynaklar

- Proje, "Asp.net Core 6 MVC + EF6 ile Blog Projesi" YouTube serisi takip edilerek öğrenme amacıyla geliştirildi; .NET 10'a uyarlandı ve rol bazlı yetkilendirme, sahiplik kontrolü gibi eklemeler yapıldı.
- Yönetim paneli teması: [Sneat](https://themeselection.com/item/sneat-free-bootstrap-html-admin-template/)
- Site teması: [Stand Blog, TemplateMo](https://templatemo.com/tm-551-stand-blog)
