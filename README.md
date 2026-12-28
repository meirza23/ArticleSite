# ArticleSite

ASP.NET Core MVC ile geliştirilmiş, katmanlı mimariye sahip çok yazarlı blog uygulaması. Ziyaretçiler makaleleri okuyup yorum yazabilir, üye olanlar kendi makalelerini yazabilir. Yöneticiler içeriği ve kullanıcıları panelden yönetir.

## Özellikler

**Site**

- Sayfalama ile makale listeleme; kategoriye ve yazara göre filtreleme
- Başlık, içerik ve kategori adında arama
- En çok okunan makaleler
- Ziyaretçi bazlı okunma sayısı (aynı ziyaretçi bir makale için bir kez sayılır)
- Üye olmadan yorum yazma; yorumlar onaylandıktan sonra yayınlanır
- Yazarları favorilere ekleme

**Üyelik**

- Kayıt olma ve e-posta doğrulama
- E-posta ile şifre sıfırlama
- Profil bilgisi, şifre ve fotoğraf güncelleme

**Panel**

- Zengin metin editörü ile makale yazma ve kapak görseli yükleme
- Makale onayı: User rolündeki yazarların makaleleri onaylandıktan sonra yayınlanır, düzenlenince tekrar onaya düşer
- Yorum, kategori ve medya yönetimi
- Çöp kutusu: silinen makale ve kategorileri geri alma ya da kalıcı silme
- Kullanıcı yönetimi, rol atama ve role göre filtreleme
- Role göre değişen özet kartları ve aylık makale grafiği

## Roller

| Rol | Yetki |
| --- | --- |
| Admin | Tüm işlemler ve kullanıcı yönetimi |
| Moderator | Tüm makaleler, yorumlar, kategoriler ve medya; onaylama ve kalıcı silme |
| User | Yalnızca kendi makaleleri ve profili |

Siteden kayıt olan herkes User rolünü alır.

## Kullanılan Teknolojiler

- .NET 10, ASP.NET Core MVC
- Entity Framework Core, SQL Server (LocalDB)
- ASP.NET Core Identity
- AutoMapper, FluentValidation, HtmlSanitizer, MailKit, NToastNotify
- Bootstrap, jQuery, Summernote, ApexCharts

## Proje Yapısı

| Proje | Görevi |
| --- | --- |
| `YoutubeBlog.Core` | Ortak temel sınıflar |
| `YoutubeBlog.Entity` | Entity'ler, DTO'lar, enum'lar, doğrulama kuralları |
| `YoutubeBlog.Data` | DbContext, mapping, migration, repository, unit of work |
| `YoutubeBlog.Service` | İş kuralları, doğrulama, AutoMapper profilleri, mail gönderimi |
| `YoutubeBlog.Web` | Controller, view, filter, view component |

## Kurulum

Gerekenler: .NET 10 SDK, SQL Server veya LocalDB, Visual Studio.

1. Projeyi klonlayın ya da ZIP olarak indirin.

2. `YoutubeBlog.Web/appsettings.json` içindeki bağlantı cümlesini kendi veritabanınıza göre düzenleyin.

3. Package Manager Console'da Default project olarak `YoutubeBlog.Data` seçin ve veritabanını oluşturun:

   ```powershell
   Update-Database
   ```

4. Mail gönderimi için `YoutubeBlog.Web` projesine sağ tıklayıp **Manage User Secrets** seçin ve gönderici hesabını yazın. Gmail kullanıyorsanız normal şifre yerine uygulama şifresi gerekir:

   ```json
   {
     "MailSettings": {
       "Email": "gonderen@example.com",
       "Password": "uygulama-sifresi"
     }
   }
   ```

   Bu ayar olmadan site çalışır, ancak kayıt olma ve şifre sıfırlama çalışmaz. Farklı bir mail sunucusu için `appsettings.json` içindeki `Host` ve `Port` değerlerini değiştirin.

5. `YoutubeBlog.Web` projesini başlangıç projesi yapıp çalıştırın.

Panel `/Panel` adresindedir ve giriş gerektirir.

## Kaynaklar

- Proje, "Asp.net Core 6 MVC + EF6 ile Blog Projesi" YouTube serisi takip edilerek öğrenme amacıyla başlatıldı ve .NET 10'a uyarlandı. Üyelik, e-posta doğrulama, yorumlar, makale onayı, favori yazarlar, medya yönetimi ve role göre yetkilendirme sonradan eklendi.
- Yönetim paneli teması: [Sneat](https://themeselection.com/item/sneat-free-bootstrap-html-admin-template/)
- Site teması: [Stand Blog, TemplateMo](https://templatemo.com/tm-551-stand-blog)
