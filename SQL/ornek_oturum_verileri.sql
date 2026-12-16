USE OyunKafeDB;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Table_Oturumlar)
BEGIN
   
    EXEC dbo.sp_Oturum_Insert @musteri_id = 1, @masa_id = 1, @urun_id = 1, @sure_saat = 3, @urun_adet = 3;
    EXEC dbo.sp_Oturum_Insert @musteri_id = 1, @masa_id = 3, @urun_id = 3, @sure_saat = 2, @urun_adet = 3;
    EXEC dbo.sp_Oturum_Insert @musteri_id = 1, @masa_id = 4, @urun_id = 2, @sure_saat = 2, @urun_adet = 2;

    
    EXEC dbo.sp_Oturum_Insert @musteri_id = 2, @masa_id = 2, @urun_id = 4, @sure_saat = 4, @urun_adet = 3;
    EXEC dbo.sp_Oturum_Insert @musteri_id = 2, @masa_id = 1, @urun_id = 1, @sure_saat = 2, @urun_adet = 2;

    
    EXEC dbo.sp_Oturum_Insert @musteri_id = 3, @masa_id = 3, @urun_id = 2, @sure_saat = 2, @urun_adet = 1;
    EXEC dbo.sp_Oturum_Insert @musteri_id = 3, @masa_id = 5, @urun_id = 3, @sure_saat = 1, @urun_adet = 2;

   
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

EXEC dbo.sp_Oturum_Select;
EXEC dbo.sp_Urun_Select;
EXEC dbo.sp_IslemLog_Select;
EXEC dbo.sp_Rapor_GenelOzet;
EXEC dbo.sp_Rapor_EnPahaliUrun;
EXEC dbo.sp_Rapor_EnCokUrunAlanMusteri;
EXEC dbo.sp_Rapor_EnCokOynananOyunTuru;
GO