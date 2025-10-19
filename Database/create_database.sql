-- Eğer 'Proje' veritabanı zaten varsa, aşağıdaki 'CREATE DATABASE' ve 'USE' satırlarını yorum satırı yapın veya silin.
-- Aksi takdirde, mevcut 'Proje' veritabanını silmeniz gerekebilir.
-- CREATE DATABASE Proje;
-- GO

USE Proje;
GO

-- Tabloları oluşturmadan önce, varsa sil.
-- Yabancı anahtar bağımlılıkları nedeniyle doğru sıraya dikkat edin.
IF OBJECT_ID('Mobil_Ekstra', 'U') IS NOT NULL DROP TABLE Mobil_Ekstra;
IF OBJECT_ID('Laptop_Ekstra', 'U') IS NOT NULL DROP TABLE Laptop_Ekstra;
IF OBJECT_ID('Urun_Eski_Fiyat', 'U') IS NOT NULL DROP TABLE Urun_Eski_Fiyat;
IF OBJECT_ID('Urun', 'U') IS NOT NULL DROP TABLE Urun;
-- IF OBJECT_ID('Kategoriler', 'U') IS NOT NULL DROP TABLE Kategoriler; -- Kategoriler tablosunu silmek istemeyebilirsiniz
-- IF OBJECT_ID('Siteler', 'U') IS NOT NULL DROP TABLE Siteler;       -- Siteler tablosunu silmek istemeyebilirsiniz

-- CREATE TABLE Siteler (
--     Site_Id INT PRIMARY KEY IDENTITY(1,1),
--     Site_Adı NVARCHAR(255) NOT NULL
-- );
-- GO

-- CREATE TABLE Kategoriler (
--     Kategori_Id INT PRIMARY KEY IDENTITY(1,1),
--     Kategori_Ad NVARCHAR(255) NOT NULL
-- );
-- GO

CREATE TABLE Urun (
    Urun_Id INT PRIMARY KEY IDENTITY(1,1),
    Marka NVARCHAR(255),
    Model NVARCHAR(255),
    Fiyat DECIMAL(18, 2),
    Org_Fiyat DECIMAL(18, 2),
    Urunurl NVARCHAR(500) NOT NULL UNIQUE, -- NVARCHAR(MAX) yerine boyut belirtildi
    Urungorsel NVARCHAR(MAX),
    Satici NVARCHAR(255),
    Guncellemetarihi DATETIME,
    Stok NVARCHAR(255),
    Kampanya NVARCHAR(MAX),
    Site INT FOREIGN KEY REFERENCES Siteler(Site_Id),
    Kategori INT FOREIGN KEY REFERENCES Kategoriler(Kategori_Id)
);
GO

CREATE TABLE Urun_Eski_Fiyat (
    Urun_Id INT FOREIGN KEY REFERENCES Urun(Urun_Id),
    Fiyat DECIMAL(18, 2),
    Tarih DATETIME
    -- Composite primary key or add an identity column if needed for uniqueness
    -- PRIMARY KEY (Urun_Id, Tarih)
);
GO

CREATE TABLE Laptop_Ekstra (
    Urun_Id INT PRIMARY KEY FOREIGN KEY REFERENCES Urun(Urun_Id),
    Hafıza NVARCHAR(255),
    Ram NVARCHAR(255),
    islemciTipi NVARCHAR(255),
    islemciNesli NVARCHAR(255),
    islemciModeli NVARCHAR(255),
    EkranEbat NVARCHAR(255),
    EkranKarti NVARCHAR(255),
    KullanimAmaci NVARCHAR(255)
);
GO

CREATE TABLE Mobil_Ekstra (
    Urun_Id INT PRIMARY KEY FOREIGN KEY REFERENCES Urun(Urun_Id),
    Renk NVARCHAR(255),
    Hafıza NVARCHAR(255)
);
GO 