/*
================================================================================
  OyunKafeOtomasyonu - Faz 2 (Adım 4 / 4)
  Dosya: 04_ornek_oturum_verileri.sql
  Açıklama:
    Table_Oturumlar tablosuna Stored Procedure (sp_Oturum_Insert) kullanarak
    10 adet gerçekçi örnek oturum kaydı ekler.
    Bu işlem sırasında:
      - Toplam tutarlar sunucu tarafında otomatik hesaplanır,
      - trg_Oturum_Ekle_StokDus_Ve_Logla Trigger'ı tetiklenerek stoklar düşer,
      - Table_IslemLog tablosuna otomatik log kayıtları yazılır.
  Not: SSMS'de bu dosyayı EN SON (01, 02 ve 03'ten sonra) çalıştırınız.
================================================================================
*/

USE OyunKafeDB;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Table_Oturumlar)
BEGIN
    -- Müşteri 1 (İrem Boyacı - VIP)
    EXEC dbo.sp_Oturum_Insert @musteri_id = 1, @masa_id = 1, @urun_id = 1, @sure_saat = 3, @urun_adet = 3;
    EXEC dbo.sp_Oturum_Insert @musteri_id = 1, @masa_id = 3, @urun_id = 3, @sure_saat = 2, @urun_adet = 3;
    EXEC dbo.sp_Oturum_Insert @musteri_id = 1, @masa_id = 4, @urun_id = 2, @sure_saat = 2, @urun_adet = 2;

    -- Müşteri 2 (Yasin Dimlioğlu - Standart)
    EXEC dbo.sp_Oturum_Insert @musteri_id = 2, @masa_id = 2, @urun_id = 4, @sure_saat = 4, @urun_adet = 3;
    EXEC dbo.sp_Oturum_Insert @musteri_id = 2, @masa_id = 1, @urun_id = 1, @sure_saat = 2, @urun_adet = 2;

    -- Müşteri 3 (Zeynep Kaya - Standart)
    EXEC dbo.sp_Oturum_Insert @musteri_id = 3, @masa_id = 3, @urun_id = 2, @sure_saat = 2, @urun_adet = 1;
    EXEC dbo.sp_Oturum_Insert @musteri_id = 3, @masa_id = 5, @urun_id = 3, @sure_saat = 1, @urun_adet = 2;

    -- Müşteri 4 (Emre Demir - VIP)
    EXEC dbo.sp_Oturum_Insert @musteri_id = 4, @masa_id = 4, @urun_id = 3, @sure_saat = 3, @urun_adet = 2;
    EXEC dbo.sp_Oturum_Insert @musteri_id = 4, @masa_id = 5, @urun_id = 4, @sure_saat = 2, @urun_adet = 3;
    EXEC dbo.sp_Oturum_Insert @musteri_id = 4, @masa_id = 2, @urun_id = 5, @sure_saat = 3, @urun_adet = 2;

    PRINT N'10 adet örnek oturum kaydı eklendi, stoklar düşüldü ve Table_IslemLog dolduruldu.';
END
ELSE
BEGIN
    PRINT N'Table_Oturumlar tablosunda zaten kayıt mevcut olduğu için örnek veri tekrar eklenmedi.';
END;
GO

/* ============================================================================
   HIZLI DOĞRULAMA SORGULARI (SSMS Sonuç Sekmesinden Kontrol Edebilirsiniz)
   ============================================================================ */
EXEC dbo.sp_Oturum_Select;
EXEC dbo.sp_Urun_Select;
EXEC dbo.sp_IslemLog_Select;
EXEC dbo.sp_Rapor_GenelOzet;
EXEC dbo.sp_Rapor_EnPahaliUrun;
EXEC dbo.sp_Rapor_EnCokUrunAlanMusteri;
EXEC dbo.sp_Rapor_EnCokOynananOyunTuru;
GO
