# 🎓 Öğrenci Ders Portalı / Student Course Portal (`OgrenciDersPortali`)

![.NET](https://img.shields.io/badge/.NET-ASP.NET%20Core%20MVC-512BD4?style=flat-square&logo=dotnet)
![EF Core](https://img.shields.io/badge/ORM-Entity%20Framework%20Core-blue?style=flat-square)
![SQL Server](https://img.shields.io/badge/Database-SQL%20Server-CC2927?style=flat-square&logo=microsoftsqlserver)
![Bootstrap](https://img.shields.io/badge/UI-Bootstrap%205-7952B3?style=flat-square&logo=bootstrap)

**[🇹🇷 Türkçe](#-türkçe-dokümantasyon)** | **[🇬🇧 English](#-english-documentation)**

---

## 🇹🇷 Türkçe Dokümantasyon

### 📌 Proje Hakkında
**Öğrenci Ders Portalı (`OgrenciDersPortali`)**, ASP.NET Core MVC mimarisi ve Entity Framework Core kullanılarak geliştirilmiş web tabanlı bir öğrenci yönetim uygulamasıdır. Uygulama, SQL Server veritabanı üzerinde temel CRUD (Listeleme, Ekleme, Silme) işlemlerini ve ortak arayüz şablonu (`_Layout.cshtml`) üzerinden hızlı gezinmeyi destekler.

### ✨ Mevcut Özellikler
* **Öğrenci Listeleme (`Index`):** SQL Server veritabanındaki kayıtlı öğrencilerin tablo halinde görüntülenmesi.
* **Yeni Öğrenci Ekleme (`Ekle`):** Tag Helpers ve Model Binding kullanılarak form üzerinden yeni öğrenci kaydı oluşturulması.
* **Öğrenci Silme (`Sil`):** `[HttpPost]` ve onay mekanizması ile güvenli kayıt silme işlemi.
* **Ortak Navigasyon Menüsü (`_Layout.cshtml`):** Ana Sayfa, Öğrenci Listesi ve Öğrenci Ekle sayfaları arasında doğrudan geçiş sağlayan Bootstrap tabanlı üst menü.

### 🏗️ Proje Mimarisi ve Klasör Yapısı
```text
OgrenciDersPortali/
├── Controllers/
│   ├── HomeController.cs          # Ana sayfa ve genel görünümler
│   └── OgrenciController.cs       # Öğrenci CRUD işlemleri (Index, Ekle, Sil)
├── Data/
│   └── OkulDbContext.cs           # Entity Framework Core veritabanı bağlam sınıfı
├── Models/
│   └── Ogrenci.cs                 # Öğrenci varlık modeli (Id, AdSoyad, Bolum)
├── Views/
│   ├── Ogrenci/
│   │   ├── Index.cshtml           # Öğrenci listeleme ve silme arayüzü
│   │   └── Ekle.cshtml            # Yeni öğrenci ekleme formu
│   └── Shared/
│       └── _Layout.cshtml         # Ortak HTML iskeleti ve Navbar
├── appsettings.json               # SQL Server bağlantı dizesi (Connection String)
└── Program.cs                     # Servis kayıtları (AddDbContext) ve yönlendirme (Routing)
```

### 🗄️ Veritabanı Kurulumu (SQL Server / SSMS)
Proje yerel SQL Server örneğine bağlanır. Uygulamayı çalıştırmadan önce SSMS üzerinde aşağıdaki veritabanı ve tabloyu oluşturun:

* **Veritabanı Adı:** `OgrenciDersPortaliDb`
* **Tablo Adı:** `dbo.Ogrenciler`

| Sütun Adı | Veri Tipi | Kısıtlamalar | Açıklama |
| :--- | :--- | :--- | :--- |
| `Id` | `int` | `PRIMARY KEY`, `IDENTITY(1,1)`, `NOT NULL` | Otomatik artan benzersiz öğrenci kimliği |
| `AdSoyad` | `nvarchar(100)` | `NOT NULL` | Öğrencinin adı ve soyadı |
| `Bolum` | `nvarchar(100)` | `NOT NULL` | Öğrencinin kayıtlı olduğu bölüm |

```sql
CREATE DATABASE OgrenciDersPortaliDb;
GO

USE OgrenciDersPortaliDb;
GO

CREATE TABLE dbo.Ogrenciler (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    AdSoyad NVARCHAR(100) NOT NULL,
    Bolum NVARCHAR(100) NOT NULL
);
```

### ⚙️ Kurulum ve Çalıştırma
1. Depoyu bilgisayarınıza klonlayın:
   ```bash
   git clone https://github.com/KULLANICI_ADINIZ/OgrenciDersPortali.git
   ```
2. `appsettings.json` dosyasındaki `VarsayilanBaglanti` satırını kendi SQL Server sunucu adınıza göre güncelleyin:
   ```json
   "ConnectionStrings": {
     "VarsayilanBaglanti": "Server=DESKTOP-JMRADKV\\SQLEXPRESS;Database=OgrenciDersPortaliDb;Trusted_Connection=True;TrustServerCertificate=True;"
   }
   ```
3. Visual Studio'da projeyi açın ve `Ctrl + F5` tuşlarına basarak uygulamayı başlatın.

---

## 🇬🇧 English Documentation

### 📌 About the Project
**Student Course Portal (`OgrenciDersPortali`)** is a web-based student management application built with **ASP.NET Core MVC** and **Entity Framework Core**. It performs core database CRUD operations (Read, Create, Delete) against Microsoft SQL Server and provides seamless navigation through a shared layout (`_Layout.cshtml`).

### ✨ Current Features
* **Student Listing (`Index`):** Fetches and displays all registered students from SQL Server in a structured Bootstrap table.
* **Add New Student (`Ekle`):** Creates new student records via HTML forms powered by ASP.NET Core Tag Helpers and Model Binding.
* **Delete Student (`Sil`):** Removes student records securely using `[HttpPost]` requests and confirmation prompts.
* **Shared Navigation Bar (`_Layout.cshtml`):** Responsive top navbar providing quick access to Home, Student List, and Add Student views.

### 🏗️ Project Architecture & Folder Structure
```text
OgrenciDersPortali/
├── Controllers/
│   ├── HomeController.cs          # Home and general views
│   └── OgrenciController.cs       # Student CRUD actions (Index, Ekle, Sil)
├── Data/
│   └── OkulDbContext.cs           # Entity Framework Core DbContext class
├── Models/
│   └── Ogrenci.cs                 # Student entity model (Id, AdSoyad, Bolum)
├── Views/
│   ├── Ogrenci/
│   │   ├── Index.cshtml           # Student listing and delete interface
│   │   └── Ekle.cshtml            # New student creation form
│   └── Shared/
│       └── _Layout.cshtml         # Shared HTML layout and Navbar
├── appsettings.json               # SQL Server connection string configuration
└── Program.cs                     # Dependency Injection (AddDbContext) and Routing
```

### 🗄️ Database Setup (SQL Server / SSMS)
The application connects to a local SQL Server instance. Before running the project, create the database and table in SSMS:

* **Database Name:** `OgrenciDersPortaliDb`
* **Table Name:** `dbo.Ogrenciler`

| Column Name | Data Type | Constraints | Description |
| :--- | :--- | :--- | :--- |
| `Id` | `int` | `PRIMARY KEY`, `IDENTITY(1,1)`, `NOT NULL` | Auto-incrementing unique student identifier |
| `AdSoyad` | `nvarchar(100)` | `NOT NULL` | Full name of the student |
| `Bolum` | `nvarchar(100)` | `NOT NULL` | Department of the student |

```sql
CREATE DATABASE OgrenciDersPortaliDb;
GO

USE OgrenciDersPortaliDb;
GO

CREATE TABLE dbo.Ogrenciler (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    AdSoyad NVARCHAR(100) NOT NULL,
    Bolum NVARCHAR(100) NOT NULL
);
```

### ⚙️ Installation & Running
1. Clone the repository:
   ```bash
   git clone https://github.com/YOUR_USERNAME/OgrenciDersPortali.git
   ```
2. Update the `VarsayilanBaglanti` connection string inside `appsettings.json` to match your SQL Server instance:
   ```json
   "ConnectionStrings": {
     "VarsayilanBaglanti": "Server=DESKTOP-JMRADKV\\SQLEXPRESS;Database=OgrenciDersPortaliDb;Trusted_Connection=True;TrustServerCertificate=True;"
   }
   ```
3. Open the solution in Visual Studio and press `Ctrl + F5` to run the application.
