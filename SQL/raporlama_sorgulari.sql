/*
================================================================================
  OyunKafeOtomasyonu - Faz 2 (Adım 3 / 4)
  Dosya: 03_raporlama_sorgulari.sql
  Açıklama:
    Dashboard KPI özeti ve VTYS özel analiz/raporlama Stored Procedure'leri:
      1. sp_Rapor_GenelOzet                (Dashboard KPI kartları)
      2. sp_Rapor_EnPahaliUrun             (En pahalı kafe ürünü)
      3. sp_Rapor_EnCokUrunAlanMusteri     (En çok ürün satın alan müşteriler)
      4. sp_Rapor_EnCokOynananOyunTuru     (En çok oynanan oyun türleri)
      5. sp_Rapor_EnYuksekHarcamaMusteriler(En çok harcama yapan müşteriler)
      6. sp_Rapor_EnCokSatilanUrunler      (En çok satılan kafe ürünleri)
      7. sp_Rapor_KritikStokUrunler        (Stoğu kritik eşiğin altındaki ürünler)
      8. sp_Rapor_UyelikTipineGoreAnaliz   (VIP vs Standart gelir ve kullanım analizi)
      9. sp_Rapor_KategoriBazliFiyatAnalizi(Kategori bazlı min/ort/max fiyat ve stok)
  Not: SSMS'de bu dosyayı 02_trigger_ve_index_olusturma.sql'den SONRA çalıştırınız.
================================================================================
*/

USE OyunKafeDB;
GO

-- 1) Dashboard Genel Özet (KPI Kartları için tek satırlık özet)
IF OBJECT_ID(N'dbo.sp_Rapor_GenelOzet', N'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_Rapor_GenelOzet;
GO
CREATE PROCEDURE dbo.sp_Rapor_GenelOzet
    @kritik_esik INT = 30
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        (SELECT COUNT(*) FROM dbo.Table_Musteriler)                                          AS ToplamMusteri,
        (SELECT COUNT(*) FROM dbo.Table_Musteriler WHERE uyelik_tipi = N'VIP')               AS VipMusteri,
        (SELECT COUNT(*) FROM dbo.Table_Masalar)                                             AS ToplamMasa,
        (SELECT COUNT(*) FROM dbo.Table_Masalar WHERE durum = N'Müsait')                     AS MusaitMasa,
        (SELECT COUNT(*) FROM dbo.Table_KafeUrunleri)                                        AS ToplamUrun,
        (SELECT COUNT(*) FROM dbo.Table_KafeUrunleri WHERE stok <= @kritik_esik)             AS KritikStokUrun,
        (SELECT COUNT(*) FROM dbo.Table_Oturumlar)                                           AS ToplamOturum,
        (SELECT ISNULL(SUM(toplam_tutar), 0.00) FROM dbo.Table_Oturumlar)                    AS ToplamCiro,
        (SELECT COUNT(*) FROM dbo.Table_IslemLog)                                            AS ToplamLog;
END;
GO

-- 2) En Pahalı Kafe Ürünü (Eşit fiyatta birden fazla ürün varsa hepsini getirir)
IF OBJECT_ID(N'dbo.sp_Rapor_EnPahaliUrun', N'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_Rapor_EnPahaliUrun;
GO
CREATE PROCEDURE dbo.sp_Rapor_EnPahaliUrun
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP (1) WITH TIES
        urun_id  AS N'ÜRÜN ID',
        urun_adi AS N'EN PAHALI ÜRÜN',
        kategori AS N'KATEGORİ',
        fiyat    AS N'FİYAT (TL)',
        stok     AS N'MEVCUT STOK'
    FROM dbo.Table_KafeUrunleri
    ORDER BY fiyat DESC;
END;
GO

-- 3) En Çok Ürün Satın Alan Müşteriler
IF OBJECT_ID(N'dbo.sp_Rapor_EnCokUrunAlanMusteri', N'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_Rapor_EnCokUrunAlanMusteri;
GO
CREATE PROCEDURE dbo.sp_Rapor_EnCokUrunAlanMusteri
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        m.musteri_id                          AS N'MÜŞTERİ ID',
        m.musteri_ad + N' ' + m.musteri_soyad AS N'MÜŞTERİ AD SOYAD',
        m.uyelik_tipi                         AS N'ÜYELİK TİPİ',
        COUNT(o.oturum_id)                    AS N'OTURUM SAYISI',
        SUM(CAST(o.urun_adet AS INT))         AS N'TOPLAM ÜRÜN ADEDİ',
        SUM(o.toplam_tutar)                   AS N'TOPLAM HARCAMA (TL)'
    FROM dbo.Table_Oturumlar o
    INNER JOIN dbo.Table_Musteriler m ON o.musteri_id = m.musteri_id
    GROUP BY m.musteri_id, m.musteri_ad, m.musteri_soyad, m.uyelik_tipi
    ORDER BY SUM(CAST(o.urun_adet AS INT)) DESC, SUM(o.toplam_tutar) DESC;
END;
GO

-- 4) En Çok Oynanan Oyun Türleri
IF OBJECT_ID(N'dbo.sp_Rapor_EnCokOynananOyunTuru', N'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_Rapor_EnCokOynananOyunTuru;
GO
CREATE PROCEDURE dbo.sp_Rapor_EnCokOynananOyunTuru
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        t.tur_id                                               AS N'TÜR ID',
        t.tur_adi                                              AS N'OYUN TÜRÜ',
        t.saatlik_ucret                                        AS N'SAATLİK ÜCRET (TL)',
        COUNT(o.oturum_id)                                     AS N'OTURUM SAYISI',
        SUM(CAST(o.sure_saat AS INT))                          AS N'TOPLAM SÜRE (SAAT)',
        CAST(AVG(CAST(o.sure_saat AS DECIMAL(10,2))) AS DECIMAL(10,2)) AS N'ORTALAMA SÜRE (SAAT)',
        SUM(o.toplam_tutar)                                    AS N'TOPLAM GELİR (TL)'
    FROM dbo.Table_Oturumlar o
    INNER JOIN dbo.Table_Masalar     ms ON o.masa_id = ms.masa_id
    INNER JOIN dbo.Table_OyunTurleri t  ON ms.tur_id = t.tur_id
    GROUP BY t.tur_id, t.tur_adi, t.saatlik_ucret
    ORDER BY SUM(CAST(o.sure_saat AS INT)) DESC, COUNT(o.oturum_id) DESC;
END;
GO

-- 5) En Yüksek Toplam Harcama Yapan Müşteriler
IF OBJECT_ID(N'dbo.sp_Rapor_EnYuksekHarcamaMusteriler', N'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_Rapor_EnYuksekHarcamaMusteriler;
GO
CREATE PROCEDURE dbo.sp_Rapor_EnYuksekHarcamaMusteriler
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        m.musteri_id                          AS N'MÜŞTERİ ID',
        m.musteri_ad + N' ' + m.musteri_soyad AS N'MÜŞTERİ AD SOYAD',
        m.uyelik_tipi                         AS N'ÜYELİK TİPİ',
        COUNT(o.oturum_id)                    AS N'OTURUM SAYISI',
        SUM(CAST(o.sure_saat AS INT))         AS N'TOPLAM OYUN SAATİ',
        SUM(CAST(o.urun_adet AS INT))         AS N'ALINAN ÜRÜN ADEDİ',
        SUM(o.toplam_tutar)                   AS N'TOPLAM HARCAMA (TL)'
    FROM dbo.Table_Oturumlar o
    INNER JOIN dbo.Table_Musteriler m ON o.musteri_id = m.musteri_id
    GROUP BY m.musteri_id, m.musteri_ad, m.musteri_soyad, m.uyelik_tipi
    ORDER BY SUM(o.toplam_tutar) DESC;
END;
GO

-- 6) En Çok Satılan Kafe Ürünleri ve Ürün Geliri
IF OBJECT_ID(N'dbo.sp_Rapor_EnCokSatilanUrunler', N'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_Rapor_EnCokSatilanUrunler;
GO
CREATE PROCEDURE dbo.sp_Rapor_EnCokSatilanUrunler
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        u.urun_id                                                   AS N'ÜRÜN ID',
        u.urun_adi                                                  AS N'ÜRÜN ADI',
        u.kategori                                                  AS N'KATEGORİ',
        u.fiyat                                                     AS N'BİRİM FİYAT (TL)',
        ISNULL(SUM(CAST(o.urun_adet AS INT)), 0)                    AS N'TOPLAM SATIŞ ADEDİ',
        ISNULL(SUM(CAST(o.urun_adet AS DECIMAL(10,2)) * u.fiyat), 0.00) AS N'ÜRÜN GELİRİ (TL)',
        u.stok                                                      AS N'KALAN STOK'
    FROM dbo.Table_KafeUrunleri u
    LEFT JOIN dbo.Table_Oturumlar o ON u.urun_id = o.urun_id
    GROUP BY u.urun_id, u.urun_adi, u.kategori, u.fiyat, u.stok
    ORDER BY ISNULL(SUM(CAST(o.urun_adet AS INT)), 0) DESC, u.fiyat DESC;
END;
GO

-- 7) Kritik Stok Seviyesindeki Ürünler
IF OBJECT_ID(N'dbo.sp_Rapor_KritikStokUrunler', N'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_Rapor_KritikStokUrunler;
GO
CREATE PROCEDURE dbo.sp_Rapor_KritikStokUrunler
    @esik INT = 30
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        urun_id  AS N'ÜRÜN ID',
        urun_adi AS N'ÜRÜN ADI',
        kategori AS N'KATEGORİ',
        fiyat    AS N'FİYAT (TL)',
        stok     AS N'KALAN STOK',
        CASE
            WHEN stok = 0  THEN N'TÜKENDİ'
            WHEN stok <= 15 THEN N'KRİTİK'
            ELSE N'AZALIYOR'
        END      AS N'STOK DURUMU'
    FROM dbo.Table_KafeUrunleri
    WHERE stok <= @esik
    ORDER BY stok ASC, urun_adi ASC;
END;
GO

-- 8) Üyelik Tipine Göre (VIP vs Standart) Gelir ve Kullanım Analizi
IF OBJECT_ID(N'dbo.sp_Rapor_UyelikTipineGoreAnaliz', N'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_Rapor_UyelikTipineGoreAnaliz;
GO
CREATE PROCEDURE dbo.sp_Rapor_UyelikTipineGoreAnaliz
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        m.uyelik_tipi                                                 AS N'ÜYELİK TİPİ',
        COUNT(DISTINCT m.musteri_id)                                  AS N'MÜŞTERİ SAYISI',
        COUNT(o.oturum_id)                                            AS N'OTURUM SAYISI',
        ISNULL(SUM(CAST(o.sure_saat AS INT)), 0)                      AS N'TOPLAM OYUN SAATİ',
        ISNULL(SUM(CAST(o.urun_adet AS INT)), 0)                      AS N'TOPLAM ÜRÜN ADEDİ',
        ISNULL(SUM(o.toplam_tutar), 0.00)                             AS N'TOPLAM CİRO (TL)',
        CAST(ISNULL(AVG(o.toplam_tutar), 0.00) AS DECIMAL(10,2))      AS N'ORT. OTURUM TUTARI (TL)'
    FROM dbo.Table_Musteriler m
    LEFT JOIN dbo.Table_Oturumlar o ON m.musteri_id = o.musteri_id
    GROUP BY m.uyelik_tipi
    ORDER BY ISNULL(SUM(o.toplam_tutar), 0.00) DESC;
END;
GO

-- 9) Kategori Bazlı Fiyat ve Stok Analizi
IF OBJECT_ID(N'dbo.sp_Rapor_KategoriBazliFiyatAnalizi', N'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_Rapor_KategoriBazliFiyatAnalizi;
GO
CREATE PROCEDURE dbo.sp_Rapor_KategoriBazliFiyatAnalizi
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        kategori                                          AS N'KATEGORİ',
        COUNT(*)                                          AS N'ÜRÜN SAYISI',
        MIN(fiyat)                                        AS N'EN DÜŞÜK FİYAT (TL)',
        CAST(AVG(fiyat) AS DECIMAL(10,2))                 AS N'ORTALAMA FİYAT (TL)',
        MAX(fiyat)                                        AS N'EN YÜKSEK FİYAT (TL)',
        SUM(stok)                                         AS N'TOPLAM STOK'
    FROM dbo.Table_KafeUrunleri
    GROUP BY kategori
    ORDER BY MAX(fiyat) DESC;
END;
GO
