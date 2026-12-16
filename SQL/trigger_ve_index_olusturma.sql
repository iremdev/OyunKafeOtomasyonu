/*
================================================================================
  OyunKafeOtomasyonu - Faz 2 (Adım 2 / 4)
  Dosya: 02_trigger_ve_index_olusturma.sql
  Açıklama:
    - 4 Adet Trigger (Otomatik stok düşümü/iadesi, stok düzeltme ve Table_IslemLog kaydı)
    - 6 Adet Non-Clustered Index (FK, arama ve raporlama performansı için)
  Not: SSMS'de bu dosyayı 01_stored_procedure_tum_tablolar.sql'den SONRA çalıştırınız.
================================================================================
*/

USE OyunKafeDB;
GO

/* ============================================================================
   BÖLÜM 1: TRIGGER'LAR
   ============================================================================ */

-- 1) Oturum eklendiğinde ürün stoğunu otomatik düşürür ve Table_IslemLog'a yazar
IF OBJECT_ID(N'dbo.trg_Oturum_Ekle_StokDus_Ve_Logla', N'TR') IS NOT NULL
    DROP TRIGGER dbo.trg_Oturum_Ekle_StokDus_Ve_Logla;
GO
CREATE TRIGGER dbo.trg_Oturum_Ekle_StokDus_Ve_Logla
ON dbo.Table_Oturumlar
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    -- Çoklu satır eklemelerini destekleyecek şekilde ürün bazında toplam adet düşümü
    ;WITH SatisOzet AS (
        SELECT urun_id, SUM(CAST(urun_adet AS INT)) AS toplam_adet
        FROM inserted
        WHERE urun_adet > 0
        GROUP BY urun_id
    )
    UPDATE u
    SET u.stok = u.stok - s.toplam_adet
    FROM dbo.Table_KafeUrunleri u
    INNER JOIN SatisOzet s ON u.urun_id = s.urun_id;

    -- Negatif stok koruması
    IF EXISTS (
        SELECT 1
        FROM dbo.Table_KafeUrunleri u
        INNER JOIN inserted i ON u.urun_id = i.urun_id
        WHERE u.stok < 0
    )
    BEGIN
        RAISERROR(N'İşlem iptal edildi: Ürün stoğu yetersiz (stok 0''ın altına düşemez).', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END;

    -- İşlem log kaydı
    INSERT INTO dbo.Table_IslemLog (urun_id, islem_tipi, aciklama)
    SELECT
        i.urun_id,
        N'OTURUM_SATIS',
        LEFT(
            N'Oturum #' + CAST(i.oturum_id AS NVARCHAR(10))
            + N' kapsamında ' + CAST(i.urun_adet AS NVARCHAR(10))
            + N' adet ürün satıldı ve stoktan düşüldü. Toplam Tutar: '
            + CAST(i.toplam_tutar AS NVARCHAR(20)) + N' TL',
            250
        )
    FROM inserted i;
END;
GO

-- 2) Oturum güncellendiğinde ürün veya adet değişmişse stok farkını düzeltir ve loglar
IF OBJECT_ID(N'dbo.trg_Oturum_Guncelle_StokDuzelt_Ve_Logla', N'TR') IS NOT NULL
    DROP TRIGGER dbo.trg_Oturum_Guncelle_StokDuzelt_Ve_Logla;
GO
CREATE TRIGGER dbo.trg_Oturum_Guncelle_StokDuzelt_Ve_Logla
ON dbo.Table_Oturumlar
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT (UPDATE(urun_id) OR UPDATE(urun_adet))
        RETURN;

    ;WITH StokFark AS (
        SELECT urun_id, SUM(fark) AS net_fark
        FROM (
            SELECT urun_id,  CAST(urun_adet AS INT) AS fark FROM deleted
            UNION ALL
            SELECT urun_id, -CAST(urun_adet AS INT) AS fark FROM inserted
        ) x
        GROUP BY urun_id
    )
    UPDATE u
    SET u.stok = u.stok + sf.net_fark
    FROM dbo.Table_KafeUrunleri u
    INNER JOIN StokFark sf ON u.urun_id = sf.urun_id
    WHERE sf.net_fark <> 0;

    IF EXISTS (
        SELECT 1
        FROM dbo.Table_KafeUrunleri u
        INNER JOIN inserted i ON u.urun_id = i.urun_id
        WHERE u.stok < 0
    )
    BEGIN
        RAISERROR(N'Güncelleme iptal edildi: Yeni ürün adedi için yeterli stok bulunmuyor.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END;

    INSERT INTO dbo.Table_IslemLog (urun_id, islem_tipi, aciklama)
    SELECT
        i.urun_id,
        N'OTURUM_GUNCELLE',
        LEFT(
            N'Oturum #' + CAST(i.oturum_id AS NVARCHAR(10))
            + N' güncellendi. Eski adet: ' + CAST(d.urun_adet AS NVARCHAR(10))
            + N', Yeni adet: ' + CAST(i.urun_adet AS NVARCHAR(10))
            + N'. Yeni Toplam Tutar: ' + CAST(i.toplam_tutar AS NVARCHAR(20)) + N' TL',
            250
        )
    FROM inserted i
    INNER JOIN deleted d ON i.oturum_id = d.oturum_id;
END;
GO

-- 3) Oturum silindiğinde satılan ürün adedini stoğa iade eder ve loglar
IF OBJECT_ID(N'dbo.trg_Oturum_Sil_StokIade_Ve_Logla', N'TR') IS NOT NULL
    DROP TRIGGER dbo.trg_Oturum_Sil_StokIade_Ve_Logla;
GO
CREATE TRIGGER dbo.trg_Oturum_Sil_StokIade_Ve_Logla
ON dbo.Table_Oturumlar
AFTER DELETE
AS
BEGIN
    SET NOCOUNT ON;

    ;WITH IadeOzet AS (
        SELECT urun_id, SUM(CAST(urun_adet AS INT)) AS toplam_iade
        FROM deleted
        WHERE urun_adet > 0
        GROUP BY urun_id
    )
    UPDATE u
    SET u.stok = u.stok + io.toplam_iade
    FROM dbo.Table_KafeUrunleri u
    INNER JOIN IadeOzet io ON u.urun_id = io.urun_id;

    INSERT INTO dbo.Table_IslemLog (urun_id, islem_tipi, aciklama)
    SELECT
        d.urun_id,
        N'STOK_IADE',
        LEFT(
            N'Oturum #' + CAST(d.oturum_id AS NVARCHAR(10))
            + N' silindi. ' + CAST(d.urun_adet AS NVARCHAR(10))
            + N' adet ürün stoğa iade edildi.',
            250
        )
    FROM deleted d;
END;
GO

-- 4) Kafe ürünü doğrudan eklendiğinde veya güncellendiğinde Table_IslemLog'a yazar
--    (TRIGGER_NESTLEVEL() > 1 kontrolü sayesinde oturum trigger'larının yaptığı stok
--     değişikliklerinde mükerrer log oluşturulmaz.)
IF OBJECT_ID(N'dbo.trg_Urun_Ekle_Guncelle_Logla', N'TR') IS NOT NULL
    DROP TRIGGER dbo.trg_Urun_Ekle_Guncelle_Logla;
GO
CREATE TRIGGER dbo.trg_Urun_Ekle_Guncelle_Logla
ON dbo.Table_KafeUrunleri
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF TRIGGER_NESTLEVEL() > 1
        RETURN;

    IF NOT EXISTS (SELECT 1 FROM deleted)
    BEGIN
        INSERT INTO dbo.Table_IslemLog (urun_id, islem_tipi, aciklama)
        SELECT
            i.urun_id,
            N'URUN_EKLE',
            LEFT(
                N'Yeni ürün eklendi: ' + i.urun_adi
                + N' (' + i.kategori + N') - Fiyat: '
                + CAST(i.fiyat AS NVARCHAR(20)) + N' TL, Başlangıç Stoğu: '
                + CAST(i.stok AS NVARCHAR(10)),
                250
            )
        FROM inserted i;
    END
    ELSE
    BEGIN
        INSERT INTO dbo.Table_IslemLog (urun_id, islem_tipi, aciklama)
        SELECT
            i.urun_id,
            N'URUN_GUNCELLE',
            LEFT(
                N'Ürün güncellendi: ' + i.urun_adi
                + N' | Fiyat: ' + CAST(d.fiyat AS NVARCHAR(20)) + N' -> ' + CAST(i.fiyat AS NVARCHAR(20)) + N' TL'
                + N' | Stok: ' + CAST(d.stok AS NVARCHAR(10)) + N' -> ' + CAST(i.stok AS NVARCHAR(10)),
                250
            )
        FROM inserted i
        INNER JOIN deleted d ON i.urun_id = d.urun_id;
    END;
END;
GO


/* ============================================================================
   BÖLÜM 2: NON-CLUSTERED INDEX'LER (PERFORMANS OPTİMİZASYONU)
   ============================================================================ */

-- 1) Müşteri ad/soyad aramaları ve üyelik özetleri için
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = N'IX_Musteriler_AdSoyad' AND object_id = OBJECT_ID(N'dbo.Table_Musteriler')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_Musteriler_AdSoyad
        ON dbo.Table_Musteriler (musteri_ad, musteri_soyad)
        INCLUDE (telefon, uyelik_tipi);
END;
GO

-- 2) Oyun türü ve masa durumuna göre filtreleme / JOIN performansı için
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = N'IX_Masalar_TurId_Durum' AND object_id = OBJECT_ID(N'dbo.Table_Masalar')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_Masalar_TurId_Durum
        ON dbo.Table_Masalar (tur_id, durum)
        INCLUDE (masa_adi);
END;
GO

-- 3) Kategori bazlı ürün listeleme ve en pahalı ürün analiz sorguları için
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = N'IX_KafeUrunleri_Kategori_Fiyat' AND object_id = OBJECT_ID(N'dbo.Table_KafeUrunleri')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_KafeUrunleri_Kategori_Fiyat
        ON dbo.Table_KafeUrunleri (kategori, fiyat DESC)
        INCLUDE (urun_adi, stok);
END;
GO

-- 4) Müşteri bazlı oturum geçmişi, harcama ve ürün adedi raporları için
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = N'IX_Oturumlar_MusteriId_Tarih' AND object_id = OBJECT_ID(N'dbo.Table_Oturumlar')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_Oturumlar_MusteriId_Tarih
        ON dbo.Table_Oturumlar (musteri_id, islem_tarihi DESC)
        INCLUDE (urun_adet, sure_saat, toplam_tutar);
END;
GO

-- 5) Masa/Oyun Türü ve Ürün bazlı JOIN + analiz raporları için
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = N'IX_Oturumlar_MasaId_UrunId' AND object_id = OBJECT_ID(N'dbo.Table_Oturumlar')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_Oturumlar_MasaId_UrunId
        ON dbo.Table_Oturumlar (masa_id, urun_id)
        INCLUDE (sure_saat, urun_adet, toplam_tutar);
END;
GO

-- 6) İşlem loglarının ürün bazlı ve tarihe göre azalan hızlı listelenmesi için
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = N'IX_IslemLog_UrunId_Tarih' AND object_id = OBJECT_ID(N'dbo.Table_IslemLog')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_IslemLog_UrunId_Tarih
        ON dbo.Table_IslemLog (urun_id, log_tarihi DESC)
        INCLUDE (islem_tipi);
END;
GO
