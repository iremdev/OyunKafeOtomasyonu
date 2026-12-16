using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using OyunKafeOtomasyon.Helpers;

namespace OyunKafeOtomasyon.Controls
{
    public partial class UcRaporlar : UserControl
    {
        private Button[] _raporButonlari;
        private Button _aktifButon;
        private string _aktifSpAdi = "sp_Rapor_EnPahaliUrun";
        private string _aktifBaslik = "En Pahalı Kafe Ürünü";
        private bool _kritikEsikKullan = false;
        private bool _grafiklerGorunur = true;

        private readonly List<VisualDrawingHelper.BarChartItem> _oyunGrafikVerisi = new List<VisualDrawingHelper.BarChartItem>();
        private readonly List<VisualDrawingHelper.BarChartItem> _urunGrafikVerisi = new List<VisualDrawingHelper.BarChartItem>();

        private static readonly Color[] OyunPaleti = new Color[]
        {
            Color.FromArgb(0, 184, 148),
            Color.FromArgb(108, 92, 231),
            Color.FromArgb(0, 206, 201),
            Color.FromArgb(243, 156, 18),
            Color.FromArgb(225, 112, 85)
        };

        private static readonly Color[] UrunPaleti = new Color[]
        {
            Color.FromArgb(108, 92, 231),
            Color.FromArgb(0, 206, 201),
            Color.FromArgb(0, 184, 148),
            Color.FromArgb(243, 156, 18),
            Color.FromArgb(232, 67, 147)
        };

        public UcRaporlar()
        {
            InitializeComponent();
            StilleriUygula();
            pnl_sonuc_header.Resize += (s, e) => UstBaslikHizala();
            pnl_grafik_oyun.Resize += (s, e) => pnl_grafik_oyun.Invalidate();
            pnl_grafik_urun.Resize += (s, e) => pnl_grafik_urun.Invalidate();
        }

        private void StilleriUygula()
        {
            _raporButonlari = new Button[]
            {
                btn_r_en_pahali,
                btn_r_en_cok_urun_musteri,
                btn_r_en_cok_oyun,
                btn_r_en_yuksek_harcama,
                btn_r_en_cok_satilan,
                btn_r_kritik_stok,
                btn_r_uyelik_analiz,
                btn_r_kategori_analiz
            };

            for (int i = 0; i < _raporButonlari.Length; i++)
            {
                ThemeHelper.StyleButton(_raporButonlari[i], ButtonVariant.Secondary);
                _raporButonlari[i].TextAlign = ContentAlignment.MiddleLeft;
                _raporButonlari[i].Font = new Font("Segoe UI", 9.2F, FontStyle.Bold);
            }

            ThemeHelper.StyleInput(nud_kritik_esik);
            ThemeHelper.StyleButton(btn_yenile, ButtonVariant.Info);
            ThemeHelper.StyleButton(btn_grafik_goster, ButtonVariant.Secondary);
            btn_grafik_goster.Font = new Font("Segoe UI", 8.2F, FontStyle.Bold);

            ThemeHelper.StyleDataGridView(dgv_rapor);
            ThemeHelper.EnableDoubleBuffering(pnl_grafik_oyun);
            ThemeHelper.EnableDoubleBuffering(pnl_grafik_urun);
        }

        private void UstBaslikHizala()
        {
            if (pnl_sonuc_header == null || lbl_satir_sayisi == null || btn_grafik_goster == null) return;

            int sag = pnl_sonuc_header.ClientSize.Width;
            btn_grafik_goster.Location = new Point(Math.Max(260, sag - btn_grafik_goster.Width), 6);
            lbl_satir_sayisi.Location = new Point(
                Math.Max(260, sag - lbl_satir_sayisi.Width),
                40);
        }

        private void UcRaporlar_Load(object sender, EventArgs e)
        {
            UstBaslikHizala();
            if (this.DesignMode) return;

            GrafikVerileriniYukle();
            RaporCalistir(btn_r_en_pahali, "En Pahalı Kafe Ürünü", "sp_Rapor_EnPahaliUrun", false);
        }

        public void AktifRaporuYenile()
        {
            GrafikVerileriniYukle();

            if (_aktifButon != null)
            {
                RaporCalistir(_aktifButon, _aktifBaslik, _aktifSpAdi, _kritikEsikKullan);
            }
            else
            {
                RaporCalistir(btn_r_en_pahali, "En Pahalı Kafe Ürünü", "sp_Rapor_EnPahaliUrun", false);
            }
        }

        private void GrafikVerileriniYukle()
        {
            try
            {
                // 1) En cok tercih edilen oyun turleri (sp_Rapor_EnCokOynananOyunTuru)
                _oyunGrafikVerisi.Clear();
                DataTable dtOyun = DbHelper.ExecuteStoredProcedure("sp_Rapor_EnCokOynananOyunTuru");
                int maxOyun = Math.Min(6, dtOyun.Rows.Count);
                for (int i = 0; i < maxOyun; i++)
                {
                    DataRow r = dtOyun.Rows[i];
                    string ad = Convert.ToString(r["OYUN TÜRÜ"]);
                    double saat = r["TOPLAM SÜRE (SAAT)"] != DBNull.Value ? Convert.ToDouble(r["TOPLAM SÜRE (SAAT)"]) : 0;
                    _oyunGrafikVerisi.Add(new VisualDrawingHelper.BarChartItem
                    {
                        Label = KisaEtiket(ad),
                        Value = saat,
                        ValueText = string.Format("{0:0} sa", saat)
                    });
                }

                // 2) En cok satan kafe urunleri (sp_Rapor_EnCokSatilanUrunler)
                _urunGrafikVerisi.Clear();
                DataTable dtUrun = DbHelper.ExecuteStoredProcedure("sp_Rapor_EnCokSatilanUrunler");
                int maxUrun = Math.Min(6, dtUrun.Rows.Count);
                for (int i = 0; i < maxUrun; i++)
                {
                    DataRow r = dtUrun.Rows[i];
                    string ad = Convert.ToString(r["ÜRÜN ADI"]);
                    double adet = r["TOPLAM SATIŞ ADEDİ"] != DBNull.Value ? Convert.ToDouble(r["TOPLAM SATIŞ ADEDİ"]) : 0;
                    _urunGrafikVerisi.Add(new VisualDrawingHelper.BarChartItem
                    {
                        Label = KisaEtiket(ad),
                        Value = adet,
                        ValueText = string.Format("{0:0} ad", adet)
                    });
                }

                pnl_grafik_oyun.Invalidate();
                pnl_grafik_urun.Invalidate();
            }
            catch
            {
                // Grafik yuklemede hata olursa ana rapor tablosunu etkilemesin
            }
        }

        private static string KisaEtiket(string metin)
        {
            if (string.IsNullOrWhiteSpace(metin)) return string.Empty;
            int parantez = metin.IndexOf('(');
            string temiz = parantez > 0 ? metin.Substring(0, parantez).Trim() : metin.Trim();
            return temiz.Length > 14 ? temiz.Substring(0, 13) + "…" : temiz;
        }

        private void pnl_grafik_oyun_Paint(object sender, PaintEventArgs e)
        {
            VisualDrawingHelper.DrawDarkBarChart(
                e.Graphics,
                pnl_grafik_oyun.ClientRectangle,
                "🎮 En Çok Tercih Edilen Oyun Türleri",
                "Toplam Oynanan Süre (Saat) • sp_Rapor_EnCokOynananOyunTuru",
                _oyunGrafikVerisi,
                OyunPaleti);
        }

        private void pnl_grafik_urun_Paint(object sender, PaintEventArgs e)
        {
            VisualDrawingHelper.DrawDarkBarChart(
                e.Graphics,
                pnl_grafik_urun.ClientRectangle,
                "☕ En Çok Satan Kafe Ürünleri",
                "Toplam Satış Adedi • sp_Rapor_EnCokSatilanUrunler",
                _urunGrafikVerisi,
                UrunPaleti);
        }

        private void btn_grafik_goster_Click(object sender, EventArgs e)
        {
            _grafiklerGorunur = !_grafiklerGorunur;
            tlp_grafikler.Visible = _grafiklerGorunur;
            btn_grafik_goster.Text = _grafiklerGorunur ? "📊 Grafikleri Gizle" : "📊 Grafikleri Göster";
        }

        private void RaporCalistir(Button secilenBtn, string baslik, string spAdi, bool kritikEsikGonder)
        {
            _aktifButon = secilenBtn;
            _aktifBaslik = baslik;
            _aktifSpAdi = spAdi;
            _kritikEsikKullan = kritikEsikGonder;

            for (int i = 0; i < _raporButonlari.Length; i++)
            {
                bool aktif = _raporButonlari[i] == secilenBtn;
                ThemeHelper.StyleButton(_raporButonlari[i], aktif ? ButtonVariant.Primary : ButtonVariant.Secondary);
                _raporButonlari[i].TextAlign = ContentAlignment.MiddleLeft;
                _raporButonlari[i].Font = new Font("Segoe UI", 9.2F, FontStyle.Bold);
            }

            lbl_rapor_baslik.Text = baslik;

            try
            {
                DataTable dt;
                if (kritikEsikGonder)
                {
                    int esik = Convert.ToInt32(nud_kritik_esik.Value);
                    lbl_rapor_sp.Text = string.Format("EXEC dbo.{0} @esik = {1}", spAdi, esik);
                    dt = DbHelper.ExecuteStoredProcedure(
                        spAdi,
                        new SqlParameter("@esik", SqlDbType.Int) { Value = esik });
                }
                else
                {
                    lbl_rapor_sp.Text = "EXEC dbo." + spAdi;
                    dt = DbHelper.ExecuteStoredProcedure(spAdi);
                }

                dgv_rapor.DataSource = null;
                dgv_rapor.DataSource = dt;
                KolonlariFormatla();
                lbl_satir_sayisi.Text = string.Format("{0} sonuç listelendi", dt.Rows.Count);
                UstBaslikHizala();
                dgv_rapor.ClearSelection();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(DbHelper.GetSqlErrorMessage(ex, "Rapor çalıştırılamadı."),
                    "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Rapor hatası: " + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void KolonlariFormatla()
        {
            foreach (DataGridViewColumn col in dgv_rapor.Columns)
            {
                string ad = col.Name.ToUpperInvariant();
                if (ad.Contains("(TL)") || ad.Contains("FİYAT") || ad.Contains("ÜCRET") ||
                    ad.Contains("CİRO") || ad.Contains("GELİR") || ad.Contains("HARCAMA"))
                {
                    col.DefaultCellStyle.Format = "N2";
                }
            }
        }

        private void dgv_rapor_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Value == null) return;

            string colName = dgv_rapor.Columns[e.ColumnIndex].Name;
            if (colName == "STOK DURUMU")
            {
                string durum = e.Value.ToString().Trim();
                e.CellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                if (durum == "TÜKENDİ" || durum == "KRİTİK")
                {
                    e.CellStyle.ForeColor = ThemeHelper.AccentDangerHover;
                }
                else
                {
                    e.CellStyle.ForeColor = ThemeHelper.AccentAmberHover;
                }
            }
        }

        private void btn_r_en_pahali_Click(object sender, EventArgs e)
        {
            RaporCalistir(btn_r_en_pahali, "En Pahalı Kafe Ürünü", "sp_Rapor_EnPahaliUrun", false);
        }

        private void btn_r_en_cok_urun_musteri_Click(object sender, EventArgs e)
        {
            RaporCalistir(btn_r_en_cok_urun_musteri, "En Çok Ürün Satın Alan Müşteriler", "sp_Rapor_EnCokUrunAlanMusteri", false);
        }

        private void btn_r_en_cok_oyun_Click(object sender, EventArgs e)
        {
            RaporCalistir(btn_r_en_cok_oyun, "En Çok Oynanan Oyun Türleri", "sp_Rapor_EnCokOynananOyunTuru", false);
        }

        private void btn_r_en_yuksek_harcama_Click(object sender, EventArgs e)
        {
            RaporCalistir(btn_r_en_yuksek_harcama, "En Yüksek Harcama Yapan Müşteriler", "sp_Rapor_EnYuksekHarcamaMusteriler", false);
        }

        private void btn_r_en_cok_satilan_Click(object sender, EventArgs e)
        {
            RaporCalistir(btn_r_en_cok_satilan, "En Çok Satılan Kafe Ürünleri", "sp_Rapor_EnCokSatilanUrunler", false);
        }

        private void btn_r_kritik_stok_Click(object sender, EventArgs e)
        {
            RaporCalistir(btn_r_kritik_stok, "Kritik Stok Seviyesindeki Ürünler", "sp_Rapor_KritikStokUrunler", true);
        }

        private void btn_r_uyelik_analiz_Click(object sender, EventArgs e)
        {
            RaporCalistir(btn_r_uyelik_analiz, "Üyelik Tipine Göre (VIP / Standart) Ciro Analizi", "sp_Rapor_UyelikTipineGoreAnaliz", false);
        }

        private void btn_r_kategori_analiz_Click(object sender, EventArgs e)
        {
            RaporCalistir(btn_r_kategori_analiz, "Kategori Bazlı Fiyat ve Stok Analizi", "sp_Rapor_KategoriBazliFiyatAnalizi", false);
        }

        private void btn_yenile_Click(object sender, EventArgs e)
        {
            AktifRaporuYenile();
        }
    }
}
