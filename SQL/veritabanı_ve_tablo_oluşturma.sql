CREATE DATABASE OyunKafeDB;
GO
USE OyunKafeDB;
GO

CREATE TABLE Table_OyunTurleri (
    tur_id TINYINT IDENTITY(1,1) PRIMARY KEY,
    tur_adi NVARCHAR(50) NOT NULL,
    saatlik_ucret DECIMAL(10,2) NOT NULL
);


CREATE TABLE Table_Masalar (
    masa_id INT IDENTITY(1,1) PRIMARY KEY,
    masa_adi NVARCHAR(30) NOT NULL,
    tur_id TINYINT NOT NULL FOREIGN KEY REFERENCES Table_OyunTurleri(tur_id),
    durum NVARCHAR(20) NOT NULL DEFAULT N'Müsait'
);


CREATE TABLE Table_Musteriler (
    musteri_id INT IDENTITY(1,1) PRIMARY KEY,
    musteri_ad NVARCHAR(50) NOT NULL,
    musteri_soyad NVARCHAR(50) NOT NULL,
    telefon NVARCHAR(15) NOT NULL,
    uyelik_tipi NVARCHAR(20) NOT NULL DEFAULT N'Standart',
    kayit_tarihi DATETIME2 DEFAULT SYSDATETIME()
);


CREATE TABLE Table_KafeUrunleri (
    urun_id INT IDENTITY(1,1) PRIMARY KEY,
    urun_adi NVARCHAR(100) NOT NULL,
    kategori NVARCHAR(40) NOT NULL,
    fiyat DECIMAL(10,2) NOT NULL,
    stok INT NOT NULL
);


CREATE TABLE Table_Oturumlar (
    oturum_id INT IDENTITY(1,1) PRIMARY KEY,
    musteri_id INT NOT NULL FOREIGN KEY REFERENCES Table_Musteriler(musteri_id),
    masa_id INT NOT NULL FOREIGN KEY REFERENCES Table_Masalar(masa_id),
    urun_id INT NOT NULL FOREIGN KEY REFERENCES Table_KafeUrunleri(urun_id),
    sure_saat TINYINT NOT NULL,
    urun_adet TINYINT NOT NULL,
    toplam_tutar DECIMAL(10,2) NOT NULL,
    islem_tarihi DATETIME2 DEFAULT SYSDATETIME()
);

CREATE TABLE Table_IslemLog (
    log_id INT IDENTITY(1,1) PRIMARY KEY,
    urun_id INT NOT NULL FOREIGN KEY REFERENCES Table_KafeUrunleri(urun_id) ON DELETE CASCADE,
    islem_tipi NVARCHAR(20) NOT NULL,
    aciklama NVARCHAR(250) NULL,
    log_tarihi DATETIME2 DEFAULT SYSDATETIME()
);
GO

