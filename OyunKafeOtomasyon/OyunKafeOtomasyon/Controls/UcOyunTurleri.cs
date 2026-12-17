using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using OyunKafeOtomasyon.Helpers;

namespace OyunKafeOtomasyon.Controls
{
    public partial class UcOyunTurleri : UserControl
    {
        private DataTable _tablo;
        private byte? _seciliTurId = null;
        private bool _kartGorunumuAktif = true;

        public UcOyunTurleri()
        {
            InitializeComponent();
            StilleriUygula();
            pnl_grid_header.Resize += (s, e) => AramaKutusuHizala();
        }

        private void StilleriUygula()
        {
            ThemeHelper.StyleInput(txt_tur_adi);
            ThemeHelper.StyleInput(nud_saatlik_ucret);
            ThemeHelper.StyleInput(txt_arama);

            ThemeHelper.StyleButton(btn_ekle, ButtonVariant.Primary);
            ThemeHelper.StyleButton(btn_guncelle, ButtonVariant.Warning);
            ThemeHelper.StyleButton(btn_temizle, ButtonVariant.Secondary);
            ThemeHelper.StyleButton(btn_yenile, ButtonVariant.Info);
            ThemeHelper.StyleButton(btn_sil, ButtonVariant.Danger);
            ThemeHelper.StyleToggleButton(btn_gorunum_degistir, _kartGorunumuAktif);

            ThemeHelper.StyleDataGridView(dgv_oyun_turleri);
            ThemeHelper.EnableDoubleBuffering(flp_tur_kartlari);

            GorunumuUygula();
        }

        private void GorunumuUygula()
        {
            flp_tur_kartlari.Visible = _kartGorunumuAktif;
            dgv_oyun_turleri.Visible = !_kartGorunumuAktif;
            ThemeHelper.StyleToggleButton(btn_gorunum_degistir, _kartGorunumuAktif);

            if (_kartGorunumuAktif)
            {
                flp_tur_kartlari.BringToFront();
                btn_gorunum_degistir.Text = "Liste Görünümü";
                lbl_liste_baslik.Text = "Oyun Türleri (Kart)";
            }
            else
            {
                dgv_oyun_turleri.BringToFront();
                btn_gorunum_degistir.Text = "Kart Görünümü";
                lbl_liste_baslik.Text = "Kayıtlı Oyun Türleri";
            }
        }

        private void AramaKutusuHizala()
        {
            if (pnl_grid_header == null || txt_arama == null || lbl_arama == null || btn_gorunum_degistir == null)
            {
                return;
            }

            int sag = pnl_grid_header.ClientSize.Width;
            btn_gorunum_degistir.Location = new Point(Math.Max(220, sag - btn_gorunum_degistir.Width), 9);
            int aramaGenislik = Math.Max(105, Math.Min(185, btn_gorunum_degistir.Left - 210));
            txt_arama.Width = aramaGenislik;
            txt_arama.Location = new Point(Math.Max(170, btn_gorunum_degistir.Left - txt_arama.Width - 10), 11);
            lbl_arama.Location = new Point(txt_arama.Left - lbl_arama.Width - 6, 15);
        }

        private void UcOyunTurleri_Load(object sender, EventArgs e)
        {
            AramaKutusuHizala();
            if (this.DesignMode)
            {
                return;
            }

            VerileriListele();
        }

        public void VerileriListele()
        {
            try
            {
                _tablo = DbHelper.ExecuteStoredProcedure("sp_OyunTuru_Select");
                dgv_oyun_turleri.DataSource = _tablo;
                KolonlariDuzenle();
                OzetKartlariniGuncelle();
                AramaFiltresiniUygula();
                dgv_oyun_turleri.ClearSelection();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(DbHelper.GetSqlErrorMessage(ex, "Oyun türleri listelenemedi."),
                    "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Listeleme hatası: " + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void KolonlariDuzenle()
        {
            if (dgv_oyun_turleri.Columns.Contains("ID"))
            {
                dgv_oyun_turleri.Columns["ID"].FillWeight = 35;
            }

            if (dgv_oyun_turleri.Columns.Contains("SAATLİK ÜCRET"))
            {
                dgv_oyun_turleri.Columns["SAATLİK ÜCRET"].DefaultCellStyle.Format = "N2";
                dgv_oyun_turleri.Columns["SAATLİK ÜCRET"].FillWeight = 75;
            }
        }

        private void OzetKartlariniGuncelle()
        {
            if (_tablo == null || _tablo.Rows.Count == 0)
            {
                lbl_kpi_toplam_deger.Text = "0";
                lbl_kpi_max_deger.Text = "0,00 ₺";
                lbl_kpi_ort_deger.Text = "0,00 ₺";
                return;
            }

            int adet = _tablo.Rows.Count;
            decimal maxUcret = 0m;
            decimal toplamUcret = 0m;

            foreach (DataRow row in _tablo.Rows)
            {
                decimal ucret = row["SAATLİK ÜCRET"] != DBNull.Value ? Convert.ToDecimal(row["SAATLİK ÜCRET"]) : 0m;
                if (ucret > maxUcret) maxUcret = ucret;
                toplamUcret += ucret;
            }

            lbl_kpi_toplam_deger.Text = adet.ToString();
            lbl_kpi_max_deger.Text = string.Format("{0:N2} ₺", maxUcret);
            lbl_kpi_ort_deger.Text = string.Format("{0:N2} ₺", toplamUcret / adet);
        }

        private void AramaFiltresiniUygula()
        {
            if (_tablo == null)
            {
                lbl_kayit_sayisi.Text = "0 kayıt listeleniyor";
                flp_tur_kartlari.Controls.Clear();
                return;
            }

            string aranan = txt_arama.Text.Trim();
            DataView dv = _tablo.DefaultView;
            if (string.IsNullOrEmpty(aranan))
            {
                dv.RowFilter = string.Empty;
            }
            else
            {
                string guvenli = EscapeLikeValue(aranan);
                dv.RowFilter = string.Format(
                    "CONVERT([OYUN TÜRÜ], 'System.String') LIKE '%{0}%' OR " +
                    "CONVERT([SAATLİK ÜCRET], 'System.String') LIKE '%{0}%'",
                    guvenli);
            }

            lbl_kayit_sayisi.Text = string.Format("{0} kayıt listeleniyor", dv.Count);
            OyunTuruKartlariniOlustur(dv);
        }

        private void OyunTuruKartlariniOlustur(DataView dv)
        {
            flp_tur_kartlari.SuspendLayout();
            flp_tur_kartlari.Controls.Clear();

            for (int i = 0; i < dv.Count; i++)
            {
                DataRowView rv = dv[i];
                byte turId = Convert.ToByte(rv["ID"]);
                string turAdi = Convert.ToString(rv["OYUN TÜRÜ"]);
                decimal saatlikUcret = rv["SAATLİK ÜCRET"] != DBNull.Value ? Convert.ToDecimal(rv["SAATLİK ÜCRET"]) : 0m;

                Panel kart = OyunTuruKartiOlustur(turId, turAdi, saatlikUcret);
                flp_tur_kartlari.Controls.Add(kart);
            }

            flp_tur_kartlari.ResumeLayout();
        }

        private Panel OyunTuruKartiOlustur(byte turId, string turAdi, decimal saatlikUcret)
        {
            Panel kart = new Panel
            {
                Size = new Size(228, 156),
                Margin = new Padding(6, 6, 12, 12),
                BackColor = ThemeHelper.BgCard,
                Cursor = Cursors.Hand,
                Tag = turId
            };
            ThemeHelper.EnableDoubleBuffering(kart);

            bool hover = false;
            Color vurguRengi = OyunTuruRenginiGetir(turAdi);

            kart.MouseEnter += (s, e) =>
            {
                hover = true;
                kart.Invalidate();
            };
            kart.MouseLeave += (s, e) =>
            {
                hover = false;
                kart.Invalidate();
            };
            kart.Click += (s, e) =>
            {
                OyunTuruSeciminiFormaYukle(turId, turAdi, saatlikUcret);
                KartSecimleriniYenile();
            };

            kart.Paint += (s, e) =>
            {
                Graphics g = e.Graphics;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

                bool secili = _seciliTurId.HasValue && _seciliTurId.Value == turId;
                Color dolgu = hover ? Color.FromArgb(38, 48, 70) : ThemeHelper.BgCardAlt;
                Color kenar = secili ? ThemeHelper.AccentMint : (hover ? vurguRengi : ThemeHelper.BorderColor);
                int kenarKalinlik = secili ? 2 : 1;

                VisualDrawingHelper.DrawRoundedCardBackground(
                    g,
                    kart.ClientRectangle,
                    dolgu,
                    kenar,
                    vurguRengi,
                    kenarKalinlik,
                    10);

                // Sol ustte GDI+ vektorel oyun turu ikonu
                Rectangle iconArea = new Rectangle(16, 18, 46, 46);
                VisualDrawingHelper.DrawGameTypeIcon(g, turAdi, iconArea, vurguRengi);

                // Sag ustte Tur ID rozeti
                Rectangle idBadge = new Rectangle(kart.Width - 78, 22, 64, 22);
                using (Font badgeFont = new Font("Segoe UI", 8F, FontStyle.Bold))
                {
                    VisualDrawingHelper.DrawPillBadge(
                        g,
                        "TÜR #" + turId,
                        idBadge,
                        Color.FromArgb(40, 50, 74),
                        ThemeHelper.TextSecondary,
                        badgeFont);
                }

                // Oyun Turu Adi
                using (Font titleFont = new Font("Segoe UI", 11F, FontStyle.Bold))
                using (SolidBrush titleBrush = new SolidBrush(ThemeHelper.TextPrimary))
                using (StringFormat sf = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap })
                {
                    g.DrawString(turAdi, titleFont, titleBrush, new RectangleF(16, 74, kart.Width - 32, 24), sf);
                }

                // Ayirici cizgi
                using (Pen linePen = new Pen(Color.FromArgb(70, ThemeHelper.BorderColor), 1f))
                {
                    g.DrawLine(linePen, 16, 106, kart.Width - 16, 106);
                }

                // Belirgin saatlik ucret (TL / ₺)
                using (Font priceFont = new Font("Segoe UI", 13.5F, FontStyle.Bold))
                using (SolidBrush priceBrush = new SolidBrush(ThemeHelper.AccentMint))
                {
                    g.DrawString(string.Format("₺ {0:N2}", saatlikUcret), priceFont, priceBrush, 16, 114);
                }

                using (Font perFont = new Font("Segoe UI", 8.5F, FontStyle.Regular))
                using (SolidBrush perBrush = new SolidBrush(ThemeHelper.TextSecondary))
                using (StringFormat rightFmt = new StringFormat { Alignment = StringAlignment.Far })
                {
                    g.DrawString("/ saat", perFont, perBrush, new RectangleF(16, 121, kart.Width - 32, 20), rightFmt);
                }
            };

            return kart;
        }

        private void KartSecimleriniYenile()
        {
            foreach (Control ctrl in flp_tur_kartlari.Controls)
            {
                ctrl.Invalidate();
            }
        }

        private static Color OyunTuruRenginiGetir(string oyunTuru)
        {
            string tur = (oyunTuru ?? string.Empty).ToUpperInvariant();
            if (tur.Contains("VR") || tur.Contains("SANAL")) return Color.FromArgb(0, 206, 201);
            if (tur.Contains("PS") || tur.Contains("PLAYSTATION") || tur.Contains("KONSOL")) return ThemeHelper.AccentPurpleHover;
            if (tur.Contains("SİM") || tur.Contains("SIM") || tur.Contains("YARIŞ") || tur.Contains("YARIS")) return ThemeHelper.AccentAmberHover;
            if (tur.Contains("PC") || tur.Contains("ESPOR") || tur.Contains("BİLGİSAYAR")) return ThemeHelper.AccentMint;
            return Color.FromArgb(116, 185, 255); // Genel turler icin acik mavi vurgu
        }

        private void OyunTuruSeciminiFormaYukle(byte turId, string turAdi, decimal saatlikUcret)
        {
            _seciliTurId = turId;
            txt_tur_adi.Text = turAdi;

            if (saatlikUcret >= nud_saatlik_ucret.Minimum && saatlikUcret <= nud_saatlik_ucret.Maximum)
            {
                nud_saatlik_ucret.Value = saatlikUcret;
            }

            lbl_secili_bilgi.Text = string.Format("✎ Düzenleme Modu • Kayıt ID: #{0}", _seciliTurId.Value);
            lbl_secili_bilgi.ForeColor = ThemeHelper.AccentAmberHover;
        }

        private static string EscapeLikeValue(string value)
        {
            StringBuilder sb = new StringBuilder(value.Length);
            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];
                if (c == '*' || c == '%' || c == '[' || c == ']')
                {
                    sb.Append('[').Append(c).Append(']');
                }
                else if (c == '\'')
                {
                    sb.Append("''");
                }
                else
                {
                    sb.Append(c);
                }
            }
            return sb.ToString();
        }

        private bool FormuDogrula(out string turAdi, out decimal ucret)
        {
            turAdi = txt_tur_adi.Text.Trim();
            ucret = nud_saatlik_ucret.Value;

            if (string.IsNullOrWhiteSpace(turAdi))
            {
                MessageBox.Show("Lütfen oyun türü adını giriniz.", "Eksik Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_tur_adi.Focus();
                return false;
            }

            if (ucret <= 0)
            {
                MessageBox.Show("Saatlik ücret 0'dan büyük olmalıdır.", "Geçersiz Değer",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nud_saatlik_ucret.Focus();
                return false;
            }

            return true;
        }

        private void FormuTemizle()
        {
            _seciliTurId = null;
            txt_tur_adi.Clear();
            nud_saatlik_ucret.Value = 60;
            lbl_secili_bilgi.Text = "● Yeni Kayıt Modu";
            lbl_secili_bilgi.ForeColor = ThemeHelper.AccentMint;
            dgv_oyun_turleri.ClearSelection();
            KartSecimleriniYenile();
            txt_tur_adi.Focus();
        }

        private void btn_gorunum_degistir_Click(object sender, EventArgs e)
        {
            _kartGorunumuAktif = !_kartGorunumuAktif;
            GorunumuUygula();
        }

        private void btn_ekle_Click(object sender, EventArgs e)
        {
            string turAdi;
            decimal ucret;
            if (!FormuDogrula(out turAdi, out ucret)) return;

            try
            {
                DbHelper.ExecuteNonQueryStoredProcedure(
                    "sp_OyunTuru_Insert",
                    new SqlParameter("@tur_adi", SqlDbType.NVarChar, 50) { Value = turAdi },
                    new SqlParameter("@saatlik_ucret", SqlDbType.Decimal) { Precision = 10, Scale = 2, Value = ucret }
                );

                MessageBox.Show("Oyun türü başarıyla eklendi!", "Başarılı",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                FormuTemizle();
                VerileriListele();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(DbHelper.GetSqlErrorMessage(ex, "Oyun türü eklenemedi."),
                    "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_guncelle_Click(object sender, EventArgs e)
        {
            if (!_seciliTurId.HasValue)
            {
                MessageBox.Show("Lütfen güncellemek için listeden veya kartlardan bir oyun türü seçiniz.", "Seçim Gerekli",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string turAdi;
            decimal ucret;
            if (!FormuDogrula(out turAdi, out ucret)) return;

            try
            {
                DbHelper.ExecuteNonQueryStoredProcedure(
                    "sp_OyunTuru_Update",
                    new SqlParameter("@tur_id", SqlDbType.TinyInt) { Value = _seciliTurId.Value },
                    new SqlParameter("@tur_adi", SqlDbType.NVarChar, 50) { Value = turAdi },
                    new SqlParameter("@saatlik_ucret", SqlDbType.Decimal) { Precision = 10, Scale = 2, Value = ucret }
                );

                MessageBox.Show("Oyun türü güncellendi!", "Başarılı",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                FormuTemizle();
                VerileriListele();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(DbHelper.GetSqlErrorMessage(ex, "Oyun türü güncellenemedi."),
                    "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_sil_Click(object sender, EventArgs e)
        {
            if (!_seciliTurId.HasValue)
            {
                MessageBox.Show("Lütfen silmek için listeden veya kartlardan bir oyun türü seçiniz.", "Seçim Gerekli",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult onay = MessageBox.Show(
                string.Format("'{0}' (ID: #{1}) oyun türünü silmek istediğinize emin misiniz?",
                    txt_tur_adi.Text.Trim(), _seciliTurId.Value),
                "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (onay != DialogResult.Yes) return;

            try
            {
                DbHelper.ExecuteNonQueryStoredProcedure(
                    "sp_OyunTuru_Delete",
                    new SqlParameter("@tur_id", SqlDbType.TinyInt) { Value = _seciliTurId.Value }
                );

                MessageBox.Show("Oyun türü silindi.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                FormuTemizle();
                VerileriListele();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(DbHelper.GetSqlErrorMessage(ex, "Oyun türü silinemedi."),
                    "Silme Engellendi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btn_temizle_Click(object sender, EventArgs e)
        {
            FormuTemizle();
        }

        private void btn_yenile_Click(object sender, EventArgs e)
        {
            txt_arama.Clear();
            VerileriListele();
        }

        private void txt_arama_TextChanged(object sender, EventArgs e)
        {
            AramaFiltresiniUygula();
        }

        private void dgv_oyun_turleri_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgv_oyun_turleri.Rows.Count) return;

            DataGridViewRow row = dgv_oyun_turleri.Rows[e.RowIndex];
            if (row.Cells["ID"].Value == null || row.Cells["ID"].Value == DBNull.Value) return;

            byte turId = Convert.ToByte(row.Cells["ID"].Value);
            string turAdi = Convert.ToString(row.Cells["OYUN TÜRÜ"].Value);
            decimal ucret = Convert.ToDecimal(row.Cells["SAATLİK ÜCRET"].Value);

            OyunTuruSeciminiFormaYukle(turId, turAdi, ucret);
            KartSecimleriniYenile();
        }
    }
}
