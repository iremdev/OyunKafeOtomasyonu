# Oyun Kafe Otomasyonu

Veri Tabanı Yönetim Sistemleri (VTYS) dersi final projesi olarak geliştirilen **Oyun Kafe Otomasyonu**, bir oyun kafesindeki müşteri, masa, oyun türü, kafe ürünü, oturum/satış ve stok süreçlerini tek bir masaüstü uygulamasından yönetmek için tasarlanmıştır. Uygulama C# Windows Forms (.NET Framework 4.7.2) ve MS SQL Server (`OyunKafeDB`) üzerinde çalışır. Arayüzdeki tüm veritabanı işlemleri doğrudan SQL sorgusu yerine Stored Procedure, Trigger ve Non-Clustered Index yapılarıyla yürütülür.

## Temel Özellikler ve Modüller

- **Ana Sayfa (Dashboard):** Toplam gelir, müşteri sayısı, aktif masa oranı (dairesel ilerleme halkası), kritik stok/oturum özeti, tıklanabilir masa durum kartları, son işlem aktiviteleri, gelir grafiği ve oyun türü sıralaması.
- **Müşteri Yönetimi:** Müşteri ekleme, güncelleme, silme, telefon maskesi doğrulama, VIP/Standart üyelik takibi ve anlık arama.
- **Oyun Türleri Yönetimi:** PC Espor, PlayStation 5 VIP, VR ve Yarış Simülatörü gibi oyun kategorilerinin ve saatlik ücretlerinin Kart veya Liste görünümünde yönetimi.
- **Masa Yönetimi:** Masaların oyun türlerine göre tanımlanması, `Müsait / Dolu / Bakımda` durumlarının takibi ve Kart/Liste görünüm geçişi.
- **Kafe Ürünleri Yönetimi:** Menü ürünlerinin kategori, fiyat ve stok takibi; stoku 10 ve altına düşen ürünlerde kırmızı kritik stok uyarısı.
- **Oturum ve Satış İşlemleri:** Müşteri, masa ve ürün seçimiyle toplam tutarın sunucu tarafında otomatik hesaplanması; kayıt, güncelleme ve silme sırasında Trigger ile otomatik stok düşümü ve iadesi.
- **Raporlar ve Analiz:** En pahalı ürün, en çok ürün satın alan müşteri, en çok oynanan oyun türü, en yüksek harcama yapan müşteriler, en çok satılan ürünler, kritik stoklar, üyelik tipine göre gelir ve kategori fiyat analizleri ile çubuk grafikler.
- **İşlem Logları:** Trigger'ların `Table_IslemLog` tablosuna otomatik yazdığı satış, stok iade ve ürün güncelleme kayıtlarının işlem tipine göre filtrelenerek izlenmesi.

## Kullanılan Teknolojiler

- **Programlama Dili ve Platform:** C#, .NET Framework 4.7.2, Windows Forms
- **Arayüz Çizimi:** System.Drawing (GDI+) — harici UI kütüphanesi kullanılmadan koyu tema kartlar, vektörel ikonlar, yuvarlatılmış butonlar ve grafikler
- **Veritabanı:** Microsoft SQL Server (`OyunKafeDB`) ve `System.Data.SqlClient`
- **Veritabanı Nesneleri:** 30 Stored Procedure (21 CRUD + 9 Raporlama), 4 Trigger, 6 Non-Clustered Index

## Veritabanı Yapısı ve ER Diyagramı

`OyunKafeDB` veritabanı birbiriyle Foreign Key ilişkileriyle bağlı 6 tablodan oluşur:

- **Table_OyunTurleri:** Oyun kategorilerini ve saatlik ücretlerini tutar.
- **Table_Masalar:** Oyun masalarını, bağlı oldukları oyun türünü (`tur_id`) ve anlık durumlarını tutar.
- **Table_Musteriler:** Müşteri ad, soyad, telefon, üyelik tipi (`Standart`, `VIP`) ve kayıt tarihini tutar.
- **Table_KafeUrunleri:** Kafe ürünlerini, kategorilerini, birim fiyatlarını ve stok miktarlarını tutar.
- **Table_Oturumlar:** Müşteri, masa ve ürün ilişkisiyle oynanan saat, ürün adedi, toplam tutar ve işlem tarihini tutar.
- **Table_IslemLog:** `Table_KafeUrunleri` tablosuna (`urun_id`, `ON DELETE CASCADE`) bağlı olarak Trigger'ların ürettiği otomatik işlem kayıtlarını tutar.

Veritabanı katmanında uygulanan temel yapılar:
- **Stored Procedure:** Arayüzden doğrudan `INSERT`, `UPDATE` veya `DELETE` sorgusu atılmaz; tüm CRUD ve analiz sorguları `Helpers/DbHelper.cs` üzerinden Stored Procedure olarak çağrılır.
- **Trigger:** `trg_Oturum_Ekle_StokDus_Ve_Logla`, `trg_Oturum_Guncelle_StokDuzelt_Ve_Logla`, `trg_Oturum_Sil_StokIade_Ve_Logla` ve `trg_Urun_Ekle_Guncelle_Logla` (`TRIGGER_NESTLEVEL() <= 1` korumalı) ile stok bütünlüğü ve loglama otomatik sağlanır.
- **Non-Clustered Index:** `IX_Musteriler_AdSoyad`, `IX_Masalar_TurId_Durum`, `IX_KafeUrunleri_Kategori_Fiyat`, `IX_Oturumlar_MusteriId_Tarih`, `IX_Oturumlar_MasaId_UrunId` ve `IX_IslemLog_UrunId_Tarih` ile arama, JOIN ve raporlama sorguları hızlandırılır.

![OyunKafeDB ER Diyagramı](Diyagram/erdiyagram%C4%B1.png)

## Ekran Görüntüleri

| Giriş Ekranı | Ana Sayfa (Dashboard) |
| --- | --- |
| ![Giriş Ekranı](Screenshots/01_giris_ekrani.png) | ![Ana Sayfa](Screenshots/02_ana_sayfa_dashboard.png) |

| Müşteri Yönetimi | Oyun Türleri (Kart Görünümü) |
| --- | --- |
| ![Müşteri Yönetimi](Screenshots/03_musteri_yonetimi.png) | ![Oyun Türleri](Screenshots/04_oyun_turleri_kart.png) |

| Masa Planı (Kart Görünümü) | Kafe Ürünleri ve Kritik Stok |
| --- | --- |
| ![Masa Planı](Screenshots/05_masa_plani_kart.png) | ![Kafe Ürünleri](Screenshots/06_kafe_urunleri_kart.png) |

| Oturum ve Satış | Raporlar ve Grafikler |
| --- | --- |
| ![Oturum ve Satış](Screenshots/07_oturum_satis.png) | ![Raporlar ve Grafikler](Screenshots/08_raporlar_grafik.png) |

| İşlem Logları |
| --- |
| ![İşlem Logları](Screenshots/09_islem_loglari.png) |

## Kurulum ve Çalıştırma

1. **Veritabanı Scriptlerini Çalıştırın (SSMS):** `SQL/` klasöründeki dosyaları SQL Server Management Studio içinde aşağıdaki sırayla açıp çalıştırın:
   1. `SQL/veritabanı_ve_tablo_oluşturma.sql`
   2. `SQL/tablolara_veri_girisi.sql`
   3. `SQL/stored_procedure_oluşturma.sql`
   4. `SQL/01_stored_procedure_tum_tablolar.sql`
   5. `SQL/02_trigger_ve_index_olusturma.sql`
   6. `SQL/03_raporlama_sorgulari.sql`
   7. `SQL/04_ornek_oturum_verileri.sql`
2. **Bağlantı Dizesini Kontrol Edin:** `OyunKafeOtomasyon/OyunKafeOtomasyon/App.config` dosyasındaki `OyunKafeConnectionString` varsayılan olarak yerel SQL Server örneğine (`Data Source=.`) Windows Authentication ile bağlanır. Farklı bir sunucu adı kullanıyorsanız `Data Source` alanını güncelleyin.
3. **Visual Studio'da Başlatın:** `OyunKafeOtomasyon/OyunKafeOtomasyon.slnx` dosyasını Visual Studio ile açın, projeyi derleyin (`Ctrl + Shift + B`) ve başlatın (`F5`). Giriş ekranındaki **SİSTEME BAĞLAN** butonuna tıklayarak ana panele geçebilirsiniz.

## Klasör Yapısı

```text
OyunKafeOtomasyonu/
├── Diyagram/
│   └── erdiyagramı.png
├── Screenshots/
├── SQL/
│   ├── veritabanı_ve_tablo_oluşturma.sql
│   ├── tablolara_veri_girisi.sql
│   ├── stored_procedure_oluşturma.sql
│   ├── 01_stored_procedure_tum_tablolar.sql
│   ├── 02_trigger_ve_index_olusturma.sql
│   ├── 03_raporlama_sorgulari.sql
│   └── 04_ornek_oturum_verileri.sql
├── OyunKafeOtomasyon/
│   ├── OyunKafeOtomasyon.slnx
│   └── OyunKafeOtomasyon/
│       ├── App.config
│       ├── Form1.cs / Form1.Designer.cs
│       ├── Form_AnaMenu.cs / Form_AnaMenu.Designer.cs
│       ├── Helpers/
│       │   ├── DbHelper.cs
│       │   ├── ThemeHelper.cs
│       │   └── VisualDrawingHelper.cs
│       └── Controls/
│           ├── UcDashboard.cs
│           ├── UcMusteriler.cs
│           ├── UcOyunTurleri.cs
│           ├── UcMasalar.cs
│           ├── UcKafeUrunleri.cs
│           ├── UcOturumlar.cs
│           ├── UcRaporlar.cs
│           └── UcIslemLog.cs
├── .gitignore
└── README.md
```
