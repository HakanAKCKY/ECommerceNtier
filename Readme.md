# ECommerce NTier Architecture

Bu proje, Northwind veritabaný model alýnarak bir e-ticaret uygulamasý geliþtirmek amacýyla oluþturulmuþtur. Proje, .NET 7 ve Blazor teknolojileri kullanýlarak N-Tier (Çok Katmanlý) mimari ile yapýlandýrýlmýþtýr.

---

## Katmanlar (Layers)

### 1. MODEL

Projenin temel varlýklarýný (entity) barýndýran katmandýr. Amaç, ileride farklý bir model kullanýlmak istendiðinde kolayca deðiþtirilebilir ve modüler bir yapý sunmaktýr.

- **Entities**: Veritabanýnda tablo olarak karþýlýðý olan varlýklar.
  - `IEntity<T>`: Tüm entity'ler için temel arayüz (interface).
  - `BaseEntity`: Tüm entity'lerin türediði temel sýnýf.
  - `Category`, `Product`, `Supplier`: Ana varlýklar.

### 2. Data Access Layer (DAL)

Veritabaný iþlemlerinin ve entity yapýlandýrmalarýnýn gerçekleþtirildiði katmandýr.

- **Libraries**:
  - `Microsoft.EntityFrameworkCore.SqlServer`
  - `Microsoft.EntityFrameworkCore.Tools`
  - `Microsoft.AspNetCore.Identity.EntityFrameworkCore`
- **Context**: Veritabaný nesnelerini ve baðlantýlarýný yönetir.
- **AppUsers**: Kimlik yönetimi için özelleþtirilmiþ kullanýcý nesneleri.
- **Migrations**: Veritabaný þema yönetimi.
- **Configuration**: Entity özelliklerinin yapýlandýrýlmasý (`BaseConfiguration`).
- **Repositories**: Repository pattern ile veri eriþimi ve yönetimi.

### 3. Business Logic Layer (BLL)

Ýþ mantýðýnýn ve kurallarýnýn tanýmlandýðý, DAL ile UI arasýnda veri alýþveriþini saðlayan katmandýr.

- **Services**:
  - `ICategoryService`: Kategori iþlemleri için arayüz.
  - `CategoryService`: Kategori servisinin somut uygulamasý.
  - `IServiceManager`: Tüm entity'ler için ortak servis arayüzü.
  - `ServiceManager`: Ortak servislerin somut uygulamasý.

### 4. UI (Blazor)

Kullanýcý arayüzü Blazor ile geliþtirilmiþtir. Modern ve etkileþimli web arayüzü saðlar.

---

## Teknolojiler (Technologies)

- **.NET 7**
- **Blazor**
- **Entity Framework Core**
- **ASP.NET Core Identity**

---

## Baþlangýç (Getting Started)

1. **Projeyi klonlayýn:**