USE OyunKafeDB;
GO


CREATE PROCEDURE sp_Musteri_Select
AS
BEGIN
    SELECT musteri_id AS 'ID',
           musteri_ad AS 'AD',
           musteri_soyad AS 'SOYAD',
           telefon AS 'TELEFON',
           uyelik_tipi AS 'ÜYELİK TİPİ',
           kayit_tarihi AS 'KAYIT TARİHİ'
    FROM Table_Musteriler;
END;
GO

CREATE PROCEDURE sp_Musteri_Insert
    @musteri_ad NVARCHAR(50),
    @musteri_soyad NVARCHAR(50),
    @telefon NVARCHAR(15),
    @uyelik_tipi NVARCHAR(20)
AS
BEGIN
    INSERT INTO Table_Musteriler (musteri_ad, musteri_soyad, telefon, uyelik_tipi)
    VALUES (@musteri_ad, @musteri_soyad, @telefon, @uyelik_tipi);
END;
GO


CREATE PROCEDURE sp_Musteri_Update
    @musteri_id INT,
    @musteri_ad NVARCHAR(50),
    @musteri_soyad NVARCHAR(50),
    @telefon NVARCHAR(15),
    @uyelik_tipi NVARCHAR(20)
AS
BEGIN
    UPDATE Table_Musteriler
    SET musteri_ad = @musteri_ad,
        musteri_soyad = @musteri_soyad,
        telefon = @telefon,
        uyelik_tipi = @uyelik_tipi
    WHERE musteri_id = @musteri_id;
END;
GO


CREATE PROCEDURE sp_Musteri_Delete
    @musteri_id INT
AS
BEGIN
    DELETE FROM Table_Musteriler WHERE musteri_id = @musteri_id;
END;
GO