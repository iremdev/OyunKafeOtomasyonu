/*
================================================================================
  OyunKafeOtomasyonu - Faz 2 (Adım 1 / 4)
  Dosya: 01_stored_procedure_tum_tablolar.sql
  Açıklama:
    Table_Musteriler dışındaki tüm tablolar için CRUD Stored Procedure'leri:
      - Table_OyunTurleri  (Select, Insert, Update, Delete)
      - Table_Masalar      (Select, Insert, Update, Delete)
      - Table_KafeUrunleri (Select, Insert, Update, Delete)
      - Table_Oturumlar    (Select, Insert, Update, Delete)
      - Table_IslemLog     (Select - opsiyonel işlem tipi filtreli)
  Not: SSMS'de bu dosyayı İLK sırada çalıştırınız.
================================================================================
*/

USE OyunKafeDB;
GO

/* ============================================================================
   1. TABLE_OYUNTURLERI - CRUD STORED PROCEDURE'LERİ
   ============================================================================ */

IF OBJECT_ID(N'dbo.sp_OyunTuru_Select', N'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_OyunTuru_Select;
GO
CREATE PROCEDURE dbo.sp_OyunTuru_Select
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        tur_id        AS N'ID',
        tur_adi       AS N'OYUN TÜRÜ',
        saatlik_ucret AS N'SAATLİK ÜCRET'
    FROM dbo.Table_OyunTurleri
    ORDER BY tur_id ASC;
END;
GO

IF OBJECT_ID(N'dbo.sp_OyunTuru_Insert', N'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_OyunTuru_Insert;
GO
CREATE PROCEDURE dbo.sp_OyunTuru_Insert
    @tur_adi       NVARCHAR(50),
    @saatlik_ucret DECIMAL(10,2)
AS
BEGIN
    SET NOCOUNT ON;

    IF @saatlik_ucret <= 0
    BEGIN
        RAISERROR(N'Saatlik ücret 0''dan büyük olmalıdır.', 16, 1);
        RETURN;
    END;

    INSERT INTO dbo.Table_OyunTurleri (tur_adi, saatlik_ucret)
    VALUES (@tur_adi, @saatlik_ucret);
END;
GO

IF OBJECT_ID(N'dbo.sp_OyunTuru_Update', N'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_OyunTuru_Update;
GO
CREATE PROCEDURE dbo.sp_OyunTuru_Update
    @tur_id        TINYINT,
    @tur_adi       NVARCHAR(50),
    @saatlik_ucret DECIMAL(10,2)
AS
BEGIN
    SET NOCOUNT ON;

    IF @saatlik_ucret <= 0
    BEGIN
        RAISERROR(N'Saatlik ücret 0''dan büyük olmalıdır.', 16, 1);
        RETURN;
    END;

    UPDATE dbo.Table_OyunTurleri
    SET tur_adi       = @tur_adi,
        saatlik_ucret = @saatlik_ucret
    WHERE tur_id = @tur_id;
END;
GO

IF OBJECT_ID(N'dbo.sp_OyunTuru_Delete', N'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_OyunTuru_Delete;
GO
CREATE PROCEDURE dbo.sp_OyunTuru_Delete
    @tur_id TINYINT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM dbo.Table_OyunTurleri
    WHERE tur_id = @tur_id;
END;
GO


/* ============================================================================
   2. TABLE_MASALAR - CRUD STORED PROCEDURE'LERİ
   ============================================================================ */

IF OBJECT_ID(N'dbo.sp_Masa_Select', N'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_Masa_Select;
GO
CREATE PROCEDURE dbo.sp_Masa_Select
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        m.masa_id       AS N'ID',
        m.masa_adi      AS N'MASA ADI',
        m.tur_id        AS N'TUR_ID',
        t.tur_adi       AS N'OYUN TÜRÜ',
        t.saatlik_ucret AS N'SAATLİK ÜCRET',
        m.durum         AS N'DURUM'
    FROM dbo.Table_Masalar m
    INNER JOIN dbo.Table_OyunTurleri t ON m.tur_id = t.tur_id
    ORDER BY m.masa_id ASC;
END;
GO

IF OBJECT_ID(N'dbo.sp_Masa_Insert', N'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_Masa_Insert;
GO
CREATE PROCEDURE dbo.sp_Masa_Insert
    @masa_adi NVARCHAR(30),
    @tur_id   TINYINT,
    @durum    NVARCHAR(20) = N'Müsait'
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Table_Masalar (masa_adi, tur_id, durum)
    VALUES (@masa_adi, @tur_id, @durum);
END;
GO

IF OBJECT_ID(N'dbo.sp_Masa_Update', N'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_Masa_Update;
GO
CREATE PROCEDURE dbo.sp_Masa_Update
    @masa_id  INT,
    @masa_adi NVARCHAR(30),
    @tur_id   TINYINT,
    @durum    NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Table_Masalar
    SET masa_adi = @masa_adi,
        tur_id   = @tur_id,
        durum    = @durum
    WHERE masa_id = @masa_id;
END;
GO

IF OBJECT_ID(N'dbo.sp_Masa_Delete', N'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_Masa_Delete;
GO
CREATE PROCEDURE dbo.sp_Masa_Delete
    @masa_id INT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM dbo.Table_Masalar
    WHERE masa_id = @masa_id;
END;
GO


/* ============================================================================
   3. TABLE_KAFEURUNLERI - CRUD STORED PROCEDURE'LERİ
   ============================================================================ */

IF OBJECT_ID(N'dbo.sp_Urun_Select', N'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_Urun_Select;
GO
CREATE PROCEDURE dbo.sp_Urun_Select
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        urun_id  AS N'ID',
        urun_adi AS N'ÜRÜN ADI',
        kategori AS N'KATEGORİ',
        fiyat    AS N'FİYAT',
        stok     AS N'STOK'
    FROM dbo.Table_KafeUrunleri
    ORDER BY urun_id ASC;
END;
GO

IF OBJECT_ID(N'dbo.sp_Urun_Insert', N'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_Urun_Insert;
GO
CREATE PROCEDURE dbo.sp_Urun_Insert
    @urun_adi NVARCHAR(100),
    @kategori NVARCHAR(40),
    @fiyat    DECIMAL(10,2),
    @stok     INT
AS
BEGIN
    SET NOCOUNT ON;

    IF @fiyat < 0 OR @stok < 0
    BEGIN
        RAISERROR(N'Ürün fiyatı ve stok miktarı negatif olamaz.', 16, 1);
        RETURN;
    END;

    INSERT INTO dbo.Table_KafeUrunleri (urun_adi, kategori, fiyat, stok)
    VALUES (@urun_adi, @kategori, @fiyat, @stok);
END;
GO

IF OBJECT_ID(N'dbo.sp_Urun_Update', N'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_Urun_Update;
GO
CREATE PROCEDURE dbo.sp_Urun_Update
    @urun_id  INT,
    @urun_adi NVARCHAR(100),
    @kategori NVARCHAR(40),
    @fiyat    DECIMAL(10,2),
    @stok     INT
AS
BEGIN
    SET NOCOUNT ON;

    IF @fiyat < 0 OR @stok < 0
    BEGIN
        RAISERROR(N'Ürün fiyatı ve stok miktarı negatif olamaz.', 16, 1);
        RETURN;
    END;

    UPDATE dbo.Table_KafeUrunleri
    SET urun_adi = @urun_adi,
        kategori = @kategori,
        fiyat    = @fiyat,
        stok     = @stok
    WHERE urun_id = @urun_id;
END;
GO

IF OBJECT_ID(N'dbo.sp_Urun_Delete', N'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_Urun_Delete;
GO
CREATE PROCEDURE dbo.sp_Urun_Delete
    @urun_id INT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM dbo.Table_KafeUrunleri
    WHERE urun_id = @urun_id;
END;
GO


/* ============================================================================
   4. TABLE_OTURUMLAR - CRUD STORED PROCEDURE'LERİ
   Not: Toplam tutar (saatlik_ucret * sure_saat) + (urun_fiyat * urun_adet)
        formülüyle sunucu tarafında güvenli biçimde hesaplanır.
        Stok düşümü/iadesi ve Table_IslemLog kaydı 02_trigger_ve_index_olusturma.sql
        dosyasındaki Trigger'lar tarafından otomatik yürütülür.
   ============================================================================ */

IF OBJECT_ID(N'dbo.sp_Oturum_Select', N'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_Oturum_Select;
GO
CREATE PROCEDURE dbo.sp_Oturum_Select
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        o.oturum_id                           AS N'ID',
        o.musteri_id                          AS N'MUSTERI_ID',
        m.musteri_ad + N' ' + m.musteri_soyad AS N'MÜŞTERİ',
        o.masa_id                             AS N'MASA_ID',
        ms.masa_adi                           AS N'MASA',
        t.tur_adi                             AS N'OYUN TÜRÜ',
        o.urun_id                             AS N'URUN_ID',
        u.urun_adi                            AS N'KAFE ÜRÜNÜ',
        o.sure_saat                           AS N'SÜRE (SAAT)',
        o.urun_adet                           AS N'ÜRÜN ADET',
        o.toplam_tutar                        AS N'TOPLAM TUTAR',
        o.islem_tarihi                        AS N'İŞLEM TARİHİ'
    FROM dbo.Table_Oturumlar o
    INNER JOIN dbo.Table_Musteriler  m  ON o.musteri_id = m.musteri_id
    INNER JOIN dbo.Table_Masalar     ms ON o.masa_id    = ms.masa_id
    INNER JOIN dbo.Table_OyunTurleri t  ON ms.tur_id    = t.tur_id
    INNER JOIN dbo.Table_KafeUrunleri u ON o.urun_id    = u.urun_id
    ORDER BY o.islem_tarihi DESC, o.oturum_id DESC;
END;
GO

IF OBJECT_ID(N'dbo.sp_Oturum_Insert', N'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_Oturum_Insert;
GO
CREATE PROCEDURE dbo.sp_Oturum_Insert
    @musteri_id INT,
    @masa_id    INT,
    @urun_id    INT,
    @sure_saat  TINYINT,
    @urun_adet  TINYINT
AS
BEGIN
    SET NOCOUNT ON;

    IF @sure_saat = 0
    BEGIN
        RAISERROR(N'Oturum süresi en az 1 saat olmalıdır.', 16, 1);
        RETURN;
    END;

    DECLARE @saatlik_ucret DECIMAL(10,2);
    DECLARE @urun_fiyat    DECIMAL(10,2);
    DECLARE @mevcut_stok   INT;
    DECLARE @toplam_tutar  DECIMAL(10,2);

    SELECT @saatlik_ucret = t.saatlik_ucret
    FROM dbo.Table_Masalar ms
    INNER JOIN dbo.Table_OyunTurleri t ON ms.tur_id = t.tur_id
    WHERE ms.masa_id = @masa_id;

    IF @saatlik_ucret IS NULL
    BEGIN
        RAISERROR(N'Seçilen masa bulunamadı.', 16, 1);
        RETURN;
    END;

    SELECT @urun_fiyat = fiyat, @mevcut_stok = stok
    FROM dbo.Table_KafeUrunleri
    WHERE urun_id = @urun_id;

    IF @urun_fiyat IS NULL
    BEGIN
        RAISERROR(N'Seçilen kafe ürünü bulunamadı.', 16, 1);
        RETURN;
    END;

    IF @mevcut_stok < @urun_adet
    BEGIN
        RAISERROR(N'Yetersiz ürün stoğu! Mevcut stok: %d', 16, 1, @mevcut_stok);
        RETURN;
    END;

    SET @toplam_tutar = (@saatlik_ucret * @sure_saat) + (@urun_fiyat * @urun_adet);

    INSERT INTO dbo.Table_Oturumlar (musteri_id, masa_id, urun_id, sure_saat, urun_adet, toplam_tutar)
    VALUES (@musteri_id, @masa_id, @urun_id, @sure_saat, @urun_adet, @toplam_tutar);
END;
GO

IF OBJECT_ID(N'dbo.sp_Oturum_Update', N'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_Oturum_Update;
GO
CREATE PROCEDURE dbo.sp_Oturum_Update
    @oturum_id  INT,
    @musteri_id INT,
    @masa_id    INT,
    @urun_id    INT,
    @sure_saat  TINYINT,
    @urun_adet  TINYINT
AS
BEGIN
    SET NOCOUNT ON;

    IF @sure_saat = 0
    BEGIN
        RAISERROR(N'Oturum süresi en az 1 saat olmalıdır.', 16, 1);
        RETURN;
    END;

    DECLARE @saatlik_ucret DECIMAL(10,2);
    DECLARE @urun_fiyat    DECIMAL(10,2);
    DECLARE @toplam_tutar  DECIMAL(10,2);

    SELECT @saatlik_ucret = t.saatlik_ucret
    FROM dbo.Table_Masalar ms
    INNER JOIN dbo.Table_OyunTurleri t ON ms.tur_id = t.tur_id
    WHERE ms.masa_id = @masa_id;

    SELECT @urun_fiyat = fiyat
    FROM dbo.Table_KafeUrunleri
    WHERE urun_id = @urun_id;

    IF @saatlik_ucret IS NULL OR @urun_fiyat IS NULL
    BEGIN
        RAISERROR(N'Seçilen masa veya ürün bulunamadı.', 16, 1);
        RETURN;
    END;

    SET @toplam_tutar = (@saatlik_ucret * @sure_saat) + (@urun_fiyat * @urun_adet);

    UPDATE dbo.Table_Oturumlar
    SET musteri_id   = @musteri_id,
        masa_id      = @masa_id,
        urun_id      = @urun_id,
        sure_saat    = @sure_saat,
        urun_adet    = @urun_adet,
        toplam_tutar = @toplam_tutar
    WHERE oturum_id = @oturum_id;
END;
GO

IF OBJECT_ID(N'dbo.sp_Oturum_Delete', N'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_Oturum_Delete;
GO
CREATE PROCEDURE dbo.sp_Oturum_Delete
    @oturum_id INT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM dbo.Table_Oturumlar
    WHERE oturum_id = @oturum_id;
END;
GO


/* ============================================================================
   5. TABLE_ISLEMLOG - LİSTELEME STORED PROCEDURE'Ü
   ============================================================================ */

IF OBJECT_ID(N'dbo.sp_IslemLog_Select', N'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_IslemLog_Select;
GO
CREATE PROCEDURE dbo.sp_IslemLog_Select
    @islem_tipi NVARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        l.log_id     AS N'LOG ID',
        l.urun_id    AS N'ÜRÜN ID',
        u.urun_adi   AS N'ÜRÜN ADI',
        l.islem_tipi AS N'İŞLEM TİPİ',
        l.aciklama   AS N'AÇIKLAMA',
        l.log_tarihi AS N'LOG TARİHİ'
    FROM dbo.Table_IslemLog l
    INNER JOIN dbo.Table_KafeUrunleri u ON l.urun_id = u.urun_id
    WHERE (@islem_tipi IS NULL OR @islem_tipi = N'' OR l.islem_tipi = @islem_tipi)
    ORDER BY l.log_tarihi DESC, l.log_id DESC;
END;
GO
