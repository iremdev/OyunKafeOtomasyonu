using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using OyunKafeOtomasyon.Helpers;

namespace OyunKafeOtomasyon.Controls
{
    public partial class UcMasalar : UserControl
    {
        private DataTable _tablo;
        private int? _seciliMasaId = null;
        private bool _kartGorunumuAktif = true;

        public UcMasalar()
        {
            InitializeComponent();
            StilleriUygula();
            pnl_grid_header.Resize += (s, e) => AramaKutusuHizala();
        }

        private void StilleriUygula()
        {
            ThemeHelper.StyleInput(txt_masa_adi);
            ThemeHelper.StyleInput(cmb_oyun_turu);
            ThemeHelper.StyleInput(cmb_durum);
            ThemeHelper.StyleInput(txt_arama);

            ThemeHelper.StyleButton(btn_ekle, ButtonVariant.Primary);
            ThemeHelper.StyleButton(btn_guncelle, ButtonVariant.Warning);
            ThemeHelper.StyleButton(btn_temizle, ButtonVariant.Secondary);
            ThemeHelper.StyleButton(btn_yenile, ButtonVariant.Info);
            ThemeHelper.StyleButton(btn_sil, ButtonVariant.Danger);
            ThemeHelper.StyleToggleButton(btn_gorunum_degistir, _kartGorunumuAktif);

            ThemeHelper.StyleDataGridView(dgv_masalar);
            ThemeHelper.EnableDoubleBuffering(flp_masa_kartlari);

            if (cmb_durum.Items.Count > 0)
            {
                cmb_durum.SelectedIndex = 0;
            }

            GorunumuUygula();
        }

        private void GorunumuUygula()
        {
            flp_masa_kartlari.Visible = _kartGorunumuAktif;
            dgv_masalar.Visible = !_kartGorunumuAktif;
            ThemeHelper.StyleToggleButton(btn_gorunum_degistir, _kartGorunumuAktif);

            if (_kartGorunumuAktif)
            {
                flp_masa_kartlari.BringToFront();
                btn_gorunum_degistir.Text = "Liste Görünümü";
                lbl_liste_baslik.Text = "Masa Planı (Kart)";
            }
            else
            {
                dgv_masalar.BringToFront();
                btn_gorunum_degistir.Text = "Kart Görünümü";
                lbl_liste_baslik.Text = "Kayıtlı Masalar";
            }
        }

        private void AramaKutusuHizala()
        {
            if (pnl_grid_header == null || txt_arama == null || lbl_arama == null || btn_gorunum_degistir == null) return;

            int sag = pnl_grid_header.ClientSize.Width;
            btn_gorunum_degistir.Location = new Point(Math.Max(220, sag - btn_gorunum_degistir.Width), 9);
            int aramaGenislik = Math.Max(105, Math.Min(185, btn_gorunum_degistir.Left - 210));
            txt_arama.Width = aramaGenislik;
            txt_arama.Location = new Point(Math.Max(170, btn_gorunum_degistir.Left - txt_arama.Width - 10), 11);
            lbl_arama.Location = new Point(txt_arama.Left - lbl_arama.Width - 6, 15);
        }

        private void UcMasalar_Load(object sender, EventArgs e)
        {
            AramaKutusuHizala();
            if (this.DesignMode) return;

            VerileriYenile();
        }

        public void VerileriYenile()
        {
            OyunTurleriniDoldur();
            MasalariListele();
        }

        private void OyunTurleriniDoldur()
        {
            try
            {
                DataTable dtTurler = DbHelper.ExecuteStoredProcedure("sp_OyunTuru_Select");
                cmb_oyun_turu.DataSource = dtTurler;
                cmb_oyun_turu.DisplayMember = "OYUN TÜRÜ";
                cmb_oyun_turu.ValueMember = "ID";
            }
            catch (SqlException ex)
            {
                MessageBox.Show(DbHelper.GetSqlErrorMessage(ex, "Oyun türleri yüklenemedi."),
                    "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MasalariListele()
        {
            try
            {
                _tablo = DbHelper.ExecuteStoredProcedure("sp_Masa_Select");
                dgv_masalar.DataSource = _tablo;
                KolonlariDuzenle();
                OzetKartlariniGuncelle();
                AramaFiltresiniUygula();
                dgv_masalar.ClearSelection();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(DbHelper.GetSqlErrorMessage(ex, "Masalar listelenemedi."),
                    "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void KolonlariDuzenle()
        {
            if (dgv_masalar.Columns.Contains("TUR_ID"))
            {
                dgv_masalar.Columns["TUR_ID"].Visible = false;
            }

            if (dgv_masalar.Columns.Contains("ID"))
            {
                dgv_masalar.Columns["ID"].FillWeight = 35;
            }

            if (dgv_masalar.Columns.Contains("SAATLİK ÜCRET"))
            {
                dgv_masalar.Columns["SAATLİK ÜCRET"].DefaultCellStyle.Format = "N2";
                dgv_masalar.Columns["SAATLİK ÜCRET"].FillWeight = 75;
            }

            if (dgv_masalar.Columns.Contains("DURUM"))
            {
                dgv_masalar.Columns["DURUM"].FillWeight = 65;
            }
        }

        private void OzetKartlariniGuncelle()
        {
            if (_tablo == null) return;

            int toplam = _tablo.Rows.Count;
            int musait = 0;

            foreach (DataRow row in _tablo.Rows)
            {
                string durum = row["DURUM"] != DBNull.Value ? row["DURUM"].ToString().Trim() : string.Empty;
                if (string.Equals(durum, "Müsait", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(durum, "Boş", StringComparison.OrdinalIgnoreCase))
                {
                    musait++;
                }
            }

            lbl_kpi_toplam_deger.Text = toplam.ToString();
            lbl_kpi_musait_deger.Text = musait.ToString();
            lbl_kpi_dolu_deger.Text = (toplam - musait).ToString();
        }

        private void AramaFiltresiniUygula()
        {
            if (_tablo == null)
            {
                lbl_kayit_sayisi.Text = "0 kayıt listeleniyor";
                flp_masa_kartlari.Controls.Clear();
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
                    "CONVERT([MASA ADI], 'System.String') LIKE '%{0}%' OR " +
                    "CONVERT([OYUN TÜRÜ], 'System.String') LIKE '%{0}%' OR " +
                    "CONVERT([DURUM], 'System.String') LIKE '%{0}%'",
                    guvenli);
            }

            lbl_kayit_sayisi.Text = string.Format("{0} kayıt listeleniyor", dv.Count);
            MasaKartlariniOlustur(dv);
        }

        private void MasaKartlariniOlustur(DataView dv)
        {
            flp_masa_kartlari.SuspendLayout();
            flp_masa_kartlari.Controls.Clear();

            for (int i = 0; i < dv.Count; i++)
            {
                DataRowView rv = dv[i];
                int masaId = Convert.ToInt32(rv["ID"]);
                string masaAdi = Convert.ToString(rv["MASA ADI"]);
                byte turId = Convert.ToByte(rv["TUR_ID"]);
                string oyunTuru = Convert.ToString(rv["OYUN TÜRÜ"]);
                decimal saatlikUcret = rv["SAATLİK ÜCRET"] != DBNull.Value ? Convert.ToDecimal(rv["SAATLİK ÜCRET"]) : 0m;
                string durum = Convert.ToString(rv["DURUM"]);

                Panel kart = MasaKartiOlustur(masaId, masaAdi, turId, oyunTuru, saatlikUcret, durum);
                flp_masa_kartlari.Controls.Add(kart);
            }

            flp_masa_kartlari.ResumeLayout();
        }

        private Panel MasaKartiOlustur(int masaId, string masaAdi, byte turId, string oyunTuru, decimal saatlikUcret, string durum)
        {
            Panel kart = new Panel
            {
                Size = new Size(212, 158),
                Margin = new Padding(6, 6, 10, 10),
                BackColor = ThemeHelper.BgCard,
                Cursor = Cursors.Hand,
                Tag = masaId
            };
            ThemeHelper.EnableDoubleBuffering(kart);

            bool hover = false;

            Color durumRengi = DurumRenginiGetir(durum);
            Color ikonRengi = OyunTuruRenginiGetir(oyunTuru);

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
                MasaSeciminiFormaYukle(masaId, masaAdi, turId, durum);
                KartSecimleriniYenile();
            };

            kart.Paint += (s, e) =>
            {
                Graphics g = e.Graphics;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

                bool secili = _seciliMasaId.HasValue && _seciliMasaId.Value == masaId;
                Color dolgu = hover ? Color.FromArgb(38, 48, 70) : ThemeHelper.BgCardAlt;
                Color kenar = secili ? ThemeHelper.AccentMint : (hover ? durumRengi : ThemeHelper.BorderColor);
                int kenarKalinlik = secili ? 2 : 1;

                VisualDrawingHelper.DrawRoundedCardBackground(
                    g,
                    kart.ClientRectangle,
                    dolgu,
                    kenar,
                    durumRengi,
                    kenarKalinlik,
                    10);

                // Sol ustte GDI+ vektorel oyun turu ikonu
                Rectangle iconArea = new Rectangle(14, 18, 44, 44);
                VisualDrawingHelper.DrawGameTypeIcon(g, oyunTuru, iconArea, ikonRengi);

                // Sag ustte durum rozeti
                Rectangle badgeRect = new Rectangle(kart.Width - 96, 22, 82, 24);
                using (Font badgeFont = new Font("Segoe UI", 8F, FontStyle.Bold))
                {
                    Color badgeText = (durumRengi == ThemeHelper.AccentMint) ? ThemeHelper.TextDark : Color.White;
                    VisualDrawingHelper.DrawPillBadge(g, "● " + durum, badgeRect, durumRengi, badgeText, badgeFont);
                }

                // Masa Adi
                using (Font titleFont = new Font("Segoe UI", 12F, FontStyle.Bold))
                using (SolidBrush titleBrush = new SolidBrush(ThemeHelper.TextPrimary))
                using (StringFormat sf = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap })
                {
                    g.DrawString(masaAdi, titleFont, titleBrush, new RectangleF(14, 72, kart.Width - 28, 24), sf);
                }

                // Oyun Turu
                using (Font subFont = new Font("Segoe UI", 8.8F, FontStyle.Regular))
                using (SolidBrush subBrush = new SolidBrush(ThemeHelper.TextSecondary))
                using (StringFormat sf = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap })
                {
                    g.DrawString(oyunTuru, subFont, subBrush, new RectangleF(14, 98, kart.Width - 28, 20), sf);
                }

                // Alt ayirici cizgi ve saatlik ucret
                using (Pen linePen = new Pen(Color.FromArgb(70, ThemeHelper.BorderColor), 1f))
                {
                    g.DrawLine(linePen, 14, 124, kart.Width - 14, 124);
                }

                using (Font priceFont = new Font("Segoe UI", 9.5F, FontStyle.Bold))
                using (SolidBrush priceBrush = new SolidBrush(ThemeHelper.AccentMint))
                {
                    g.DrawString(string.Format("{0:N2} TL / saat", saatlikUcret), priceFont, priceBrush, 14, 130);
                }

                using (Font idFont = new Font("Segoe UI", 8F, FontStyle.Regular))
                using (SolidBrush idBrush = new SolidBrush(ThemeHelper.TextSecondary))
                using (StringFormat rightFmt = new StringFormat { Alignment = StringAlignment.Far })
                {
                    g.DrawString("#" + masaId, idFont, idBrush, new RectangleF(14, 132, kart.Width - 28, 18), rightFmt);
                }
            };

            return kart;
        }

        private void KartSecimleriniYenile()
        {
            foreach (Control ctrl in flp_masa_kartlari.Controls)
            {
                ctrl.Invalidate();
            }
        }

        private static Color DurumRenginiGetir(string durum)
        {
            string d = (durum ?? string.Empty).Trim();
            if (string.Equals(d, "Müsait", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(d, "Boş", StringComparison.OrdinalIgnoreCase))
            {
                return ThemeHelper.AccentMint;
            }
            if (string.Equals(d, "Dolu", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(d, "Aktif", StringComparison.OrdinalIgnoreCase))
            {
                return Color.FromArgb(225, 112, 85); // Turuncu / Kirmizi vurgu
            }
            return Color.FromArgb(99, 110, 114); // Bakimda = Gri
        }

        private static Color OyunTuruRenginiGetir(string oyunTuru)
        {
            string tur = (oyunTuru ?? string.Empty).ToUpperInvariant();
            if (tur.Contains("VR") || tur.Contains("SANAL")) return Color.FromArgb(0, 206, 201);
            if (tur.Contains("PS") || tur.Contains("PLAYSTATION")) return ThemeHelper.AccentPurpleHover;
            if (tur.Contains("SİM") || tur.Contains("SIM") || tur.Contains("YARIŞ")) return ThemeHelper.AccentAmberHover;
            return ThemeHelper.AccentMint;
        }

        private void MasaSeciminiFormaYukle(int masaId, string masaAdi, byte turId, string durum)
        {
            _seciliMasaId = masaId;
            txt_masa_adi.Text = masaAdi;
            cmb_oyun_turu.SelectedValue = turId;

            int idx = cmb_durum.FindStringExact(durum);
            cmb_durum.SelectedIndex = idx >= 0 ? idx : 0;

            lbl_secili_bilgi.Text = string.Format("✎ Düzenleme Modu • Kayıt ID: #{0}", _seciliMasaId.Value);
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

        private bool FormuDogrula(out string masaAdi, out byte turId, out string durum)
        {
            masaAdi = txt_masa_adi.Text.Trim();
            turId = 0;
            durum = cmb_durum.SelectedItem != null ? cmb_durum.SelectedItem.ToString() : string.Empty;

            if (string.IsNullOrWhiteSpace(masaAdi))
            {
                MessageBox.Show("Lütfen masa adını giriniz.", "Eksik Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_masa_adi.Focus();
                return false;
            }

            if (cmb_oyun_turu.SelectedValue == null)
            {
                MessageBox.Show("Lütfen bir oyun türü seçiniz.", "Eksik Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmb_oyun_turu.Focus();
                return false;
            }

            turId = Convert.ToByte(cmb_oyun_turu.SelectedValue);

            if (string.IsNullOrWhiteSpace(durum))
            {
                MessageBox.Show("Lütfen masa durumunu seçiniz.", "Eksik Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void FormuTemizle()
        {
            _seciliMasaId = null;
            txt_masa_adi.Clear();
            if (cmb_oyun_turu.Items.Count > 0) cmb_oyun_turu.SelectedIndex = 0;
            if (cmb_durum.Items.Count > 0) cmb_durum.SelectedIndex = 0;

            lbl_secili_bilgi.Text = "● Yeni Kayıt Modu";
            lbl_secili_bilgi.ForeColor = ThemeHelper.AccentMint;
            dgv_masalar.ClearSelection();
            KartSecimleriniYenile();
            txt_masa_adi.Focus();
        }

        private void btn_gorunum_degistir_Click(object sender, EventArgs e)
        {
            _kartGorunumuAktif = !_kartGorunumuAktif;
            GorunumuUygula();
        }

        private void btn_ekle_Click(object sender, EventArgs e)
        {
            string masaAdi, durum;
            byte turId;
            if (!FormuDogrula(out masaAdi, out turId, out durum)) return;

            try
            {
                DbHelper.ExecuteNonQueryStoredProcedure(
                    "sp_Masa_Insert",
                    new SqlParameter("@masa_adi", SqlDbType.NVarChar, 30) { Value = masaAdi },
                    new SqlParameter("@tur_id", SqlDbType.TinyInt) { Value = turId },
                    new SqlParameter("@durum", SqlDbType.NVarChar, 20) { Value = durum }
                );

                MessageBox.Show("Masa başarıyla eklendi!", "Başarılı",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                FormuTemizle();
                MasalariListele();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(DbHelper.GetSqlErrorMessage(ex, "Masa eklenemedi."),
                    "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_guncelle_Click(object sender, EventArgs e)
        {
            if (!_seciliMasaId.HasValue)
            {
                MessageBox.Show("Lütfen güncellemek için listeden veya kartlardan bir masa seçiniz.", "Seçim Gerekli",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string masaAdi, durum;
            byte turId;
            if (!FormuDogrula(out masaAdi, out turId, out durum)) return;

            try
            {
                DbHelper.ExecuteNonQueryStoredProcedure(
                    "sp_Masa_Update",
                    new SqlParameter("@masa_id", SqlDbType.Int) { Value = _seciliMasaId.Value },
                    new SqlParameter("@masa_adi", SqlDbType.NVarChar, 30) { Value = masaAdi },
                    new SqlParameter("@tur_id", SqlDbType.TinyInt) { Value = turId },
                    new SqlParameter("@durum", SqlDbType.NVarChar, 20) { Value = durum }
                );

                MessageBox.Show("Masa bilgileri güncellendi!", "Başarılı",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                FormuTemizle();
                MasalariListele();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(DbHelper.GetSqlErrorMessage(ex, "Masa güncellenemedi."),
                    "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_sil_Click(object sender, EventArgs e)
        {
            if (!_seciliMasaId.HasValue)
            {
                MessageBox.Show("Lütfen silmek için listeden veya kartlardan bir masa seçiniz.", "Seçim Gerekli",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult onay = MessageBox.Show(
                string.Format("'{0}' (ID: #{1}) masasını silmek istediğinize emin misiniz?",
                    txt_masa_adi.Text.Trim(), _seciliMasaId.Value),
                "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (onay != DialogResult.Yes) return;

            try
            {
                DbHelper.ExecuteNonQueryStoredProcedure(
                    "sp_Masa_Delete",
                    new SqlParameter("@masa_id", SqlDbType.Int) { Value = _seciliMasaId.Value }
                );

                MessageBox.Show("Masa kaydı silindi.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                FormuTemizle();
                MasalariListele();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(DbHelper.GetSqlErrorMessage(ex, "Masa silinemedi."),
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
            VerileriYenile();
        }

        private void txt_arama_TextChanged(object sender, EventArgs e)
        {
            AramaFiltresiniUygula();
        }

        private void dgv_masalar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgv_masalar.Rows.Count) return;

            DataGridViewRow row = dgv_masalar.Rows[e.RowIndex];
            if (row.Cells["ID"].Value == null || row.Cells["ID"].Value == DBNull.Value) return;

            int masaId = Convert.ToInt32(row.Cells["ID"].Value);
            string masaAdi = Convert.ToString(row.Cells["MASA ADI"].Value);
            byte turId = row.Cells["TUR_ID"].Value != null && row.Cells["TUR_ID"].Value != DBNull.Value
                ? Convert.ToByte(row.Cells["TUR_ID"].Value)
                : (byte)0;
            string durum = Convert.ToString(row.Cells["DURUM"].Value);

            MasaSeciminiFormaYukle(masaId, masaAdi, turId, durum);
            KartSecimleriniYenile();
        }

        private void dgv_masalar_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            if (dgv_masalar.Columns[e.ColumnIndex].Name == "DURUM" && e.Value != null)
            {
                string durum = e.Value.ToString().Trim();
                e.CellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                e.CellStyle.ForeColor = DurumRenginiGetir(durum);
            }
        }
    }
}
