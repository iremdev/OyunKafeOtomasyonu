USE OyunKafeDB;
GO

INSERT INTO Table_OyunTurleri (tur_adi, saatlik_ucret) VALUES
(N'PC Espor (RTX 4070)', 60.00),
(N'PlayStation 5 VIP', 90.00),
(N'VR Sanal Gerçeklik', 120.00),
(N'Yarış Simülatörü', 100.00);

INSERT INTO Table_Masalar (masa_adi, tur_id, durum) VALUES
(N'PC-01', 1, N'Müsait'),
(N'PC-02', 1, N'Müsait'),
(N'PS5-VIP-1', 2, N'Müsait'),
(N'VR-ARENA-1', 3, N'Müsait'),
(N'SIM-01', 4, N'Müsait');

INSERT INTO Table_Musteriler (musteri_ad, musteri_soyad, telefon, uyelik_tipi) VALUES
(N'İrem', N'Boyacı', '05315674839', N'VIP'),
(N'Yasin', N'Dimlioğlu', '05447465930', N'Standart'),
(N'Zeynep', N'Kaya', '05442223344', N'Standart'),
(N'Emre', N'Demir', '05553334455', N'VIP');



INSERT INTO Table_KafeUrunleri (urun_adi, kategori, fiyat, stok) VALUES
(N'Enerji İçeceği (250ml)', N'İçecek', 45.00, 50),
(N'Soğuk Kahve', N'İçecek', 55.00, 40),
(N'Karışık Tost', N'Sıcak Yemek', 85.00, 30),
(N'Patates Kızartması', N'Atıştırmalık', 70.00, 35),
(N'Su (500ml)', N'İçecek', 15.00, 100);
GO